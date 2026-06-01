using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ImageFilteringWinForms
{
    public partial class Form1 : Form
    {
        private Bitmap originalImage = null;
        private Bitmap filteredImage = null;

        public Form1()
        {
            InitializeComponent();
            comboFilterType.SelectedIndex = 0;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.png, *.bmp)|*.jpg;*.jpeg;*.png;*.bmp|All files (*.*)|*.*";
                openFileDialog.Title = "Выберите изображение для обработки";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        originalImage = new Bitmap(openFileDialog.FileName);
                        pictureBoxOriginal.Image = originalImage;
                        filteredImage = null;
                        pictureBoxFiltered.Image = null;
                        statusLabel.Text = $"Загружено: {originalImage.Width}x{originalImage.Height}";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (originalImage == null)
            {
                MessageBox.Show("Сначала загрузите изображение.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cursor = Cursors.WaitCursor;
            btnApply.Enabled = false;
            statusLabel.Text = "Применение фильтра...";

            try
            {
                int selectedIndex = comboFilterType.SelectedIndex;
                switch (selectedIndex)
                {
                    case 0: // Линейная фильтрация (размытие 3x3)
                        filteredImage = ApplyLinearFilterBlur3x3(originalImage);
                        break;
                    case 1: // Линейная фильтрация (размытие 5x5)
                        filteredImage = ApplyLinearFilterBlur5x5(originalImage);
                        break;
                    case 2: // Линейная фильтрация (резкость)
                        filteredImage = ApplyLinearFilterSharpness(originalImage);
                        break;
                    case 3: // Медианная фильтрация (окно 3x3)
                        filteredImage = ApplyMedianFilter(originalImage, 3);
                        break;
                    case 4: // Медианная фильтрация (окно 5x5)
                        filteredImage = ApplyMedianFilter(originalImage, 5);
                        break;
                    case 5: // Медианная фильтрация (окно 7x7)
                        filteredImage = ApplyMedianFilter(originalImage, 7);
                        break;
                    default:
                        filteredImage = (Bitmap)originalImage.Clone();
                        break;
                }

                pictureBoxFiltered.Image = filteredImage;
                statusLabel.Text = $"Фильтр применён. Размер: {filteredImage.Width}x{filteredImage.Height}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при применении фильтра: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Ошибка фильтрации";
            }
            finally
            {
                btnApply.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (filteredImage == null)
            {
                MessageBox.Show("Сначала примените фильтр к изображению.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "JPEG Image (*.jpg)|*.jpg|PNG Image (*.png)|*.png|Bitmap Image (*.bmp)|*.bmp";
                saveFileDialog.Title = "Сохранить результат фильтрации";
                saveFileDialog.FileName = "out.jpg";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ImageFormat format = ImageFormat.Jpeg;
                        string ext = System.IO.Path.GetExtension(saveFileDialog.FileName).ToLower();
                        if (ext == ".png")
                            format = ImageFormat.Png;
                        else if (ext == ".bmp")
                            format = ImageFormat.Bmp;

                        filteredImage.Save(saveFileDialog.FileName, format);
                        statusLabel.Text = $"Результат сохранён: {saveFileDialog.FileName}";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // --- Алгоритмы фильтрации (аналогичные консольной версии) ---

        private Bitmap ApplyLinearFilter(Bitmap original)
        {
            float[,] kernel = {
                { 1f/9, 1f/9, 1f/9 },
                { 1f/9, 1f/9, 1f/9 },
                { 1f/9, 1f/9, 1f/9 }
            };
            int kernelSize = 3;
            int kernelRadius = kernelSize / 2;

            Bitmap result = new Bitmap(original.Width, original.Height);

            BitmapData originalData = original.LockBits(
                new Rectangle(0, 0, original.Width, original.Height),
                ImageLockMode.ReadOnly,
                PixelFormat.Format24bppRgb
            );
            BitmapData resultData = result.LockBits(
                new Rectangle(0, 0, result.Width, result.Height),
                ImageLockMode.WriteOnly,
                PixelFormat.Format24bppRgb
            );

            int bytesPerPixel = 3;
            int originalStride = originalData.Stride;
            int resultStride = resultData.Stride;

            byte[] originalBuffer = new byte[Math.Abs(originalStride) * original.Height];
            byte[] resultBuffer = new byte[Math.Abs(resultStride) * result.Height];

            Marshal.Copy(originalData.Scan0, originalBuffer, 0, originalBuffer.Length);

            for (int y = kernelRadius; y < original.Height - kernelRadius; y++)
            {
                for (int x = kernelRadius; x < original.Width - kernelRadius; x++)
                {
                    float sumR = 0, sumG = 0, sumB = 0;

                    for (int ky = -kernelRadius; ky <= kernelRadius; ky++)
                    {
                        for (int kx = -kernelRadius; kx <= kernelRadius; kx++)
                        {
                            int pixelX = x + kx;
                            int pixelY = y + ky;

                            int index = pixelY * originalStride + pixelX * bytesPerPixel;

                            float weight = kernel[ky + kernelRadius, kx + kernelRadius];

                            sumB += originalBuffer[index] * weight;
                            sumG += originalBuffer[index + 1] * weight;
                            sumR += originalBuffer[index + 2] * weight;
                        }
                    }

                    int resultIndex = y * resultStride + x * bytesPerPixel;
                    resultBuffer[resultIndex] = ClampToByte(sumB);
                    resultBuffer[resultIndex + 1] = ClampToByte(sumG);
                    resultBuffer[resultIndex + 2] = ClampToByte(sumR);
                }
            }

            CopyBorderPixels(originalBuffer, resultBuffer, original.Width, original.Height,
                            originalStride, resultStride, bytesPerPixel, kernelRadius);

            Marshal.Copy(resultBuffer, 0, resultData.Scan0, resultBuffer.Length);

            original.UnlockBits(originalData);
            result.UnlockBits(resultData);

            return result;
        }

        private Bitmap ApplyMedianFilter(Bitmap original, int windowSize)
        {
            if (windowSize % 2 == 0) windowSize++;
            int windowRadius = windowSize / 2;

            Bitmap result = new Bitmap(original.Width, original.Height);

            BitmapData originalData = original.LockBits(
                new Rectangle(0, 0, original.Width, original.Height),
                ImageLockMode.ReadOnly,
                PixelFormat.Format24bppRgb
            );
            BitmapData resultData = result.LockBits(
                new Rectangle(0, 0, result.Width, result.Height),
                ImageLockMode.WriteOnly,
                PixelFormat.Format24bppRgb
            );

            int bytesPerPixel = 3;
            int originalStride = originalData.Stride;
            int resultStride = resultData.Stride;

            byte[] originalBuffer = new byte[Math.Abs(originalStride) * original.Height];
            byte[] resultBuffer = new byte[Math.Abs(resultStride) * result.Height];

            Marshal.Copy(originalData.Scan0, originalBuffer, 0, originalBuffer.Length);

            byte[] windowR = new byte[windowSize * windowSize];
            byte[] windowG = new byte[windowSize * windowSize];
            byte[] windowB = new byte[windowSize * windowSize];

            for (int y = windowRadius; y < original.Height - windowRadius; y++)
            {
                for (int x = windowRadius; x < original.Width - windowRadius; x++)
                {
                    int windowIndex = 0;

                    for (int wy = -windowRadius; wy <= windowRadius; wy++)
                    {
                        for (int wx = -windowRadius; wx <= windowRadius; wx++)
                        {
                            int pixelX = x + wx;
                            int pixelY = y + wy;

                            int index = pixelY * originalStride + pixelX * bytesPerPixel;

                            windowB[windowIndex] = originalBuffer[index];
                            windowG[windowIndex] = originalBuffer[index + 1];
                            windowR[windowIndex] = originalBuffer[index + 2];
                            windowIndex++;
                        }
                    }

                    Array.Sort(windowB);
                    Array.Sort(windowG);
                    Array.Sort(windowR);

                    int medianIndex = windowSize * windowSize / 2;

                    int resultIndex = y * resultStride + x * bytesPerPixel;
                    resultBuffer[resultIndex] = windowB[medianIndex];
                    resultBuffer[resultIndex + 1] = windowG[medianIndex];
                    resultBuffer[resultIndex + 2] = windowR[medianIndex];
                }
            }

            CopyBorderPixels(originalBuffer, resultBuffer, original.Width, original.Height,
                            originalStride, resultStride, bytesPerPixel, windowRadius);

            Marshal.Copy(resultBuffer, 0, resultData.Scan0, resultBuffer.Length);

            original.UnlockBits(originalData);
            result.UnlockBits(resultData);

            return result;
        }

        private void CopyBorderPixels(byte[] source, byte[] dest, int width, int height,
                                     int sourceStride, int destStride, int bytesPerPixel, int border)
        {
            for (int y = 0; y < border; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int sourceIndex = y * sourceStride + x * bytesPerPixel;
                    int destIndex = y * destStride + x * bytesPerPixel;

                    dest[destIndex] = source[sourceIndex];
                    dest[destIndex + 1] = source[sourceIndex + 1];
                    dest[destIndex + 2] = source[sourceIndex + 2];
                }
            }

            for (int y = height - border; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int sourceIndex = y * sourceStride + x * bytesPerPixel;
                    int destIndex = y * destStride + x * bytesPerPixel;

                    dest[destIndex] = source[sourceIndex];
                    dest[destIndex + 1] = source[sourceIndex + 1];
                    dest[destIndex + 2] = source[sourceIndex + 2];
                }
            }

            for (int y = border; y < height - border; y++)
            {
                for (int x = 0; x < border; x++)
                {
                    int sourceIndex = y * sourceStride + x * bytesPerPixel;
                    int destIndex = y * destStride + x * bytesPerPixel;

                    dest[destIndex] = source[sourceIndex];
                    dest[destIndex + 1] = source[sourceIndex + 1];
                    dest[destIndex + 2] = source[sourceIndex + 2];
                }

                for (int x = width - border; x < width; x++)
                {
                    int sourceIndex = y * sourceStride + x * bytesPerPixel;
                    int destIndex = y * destStride + x * bytesPerPixel;

                    dest[destIndex] = source[sourceIndex];
                    dest[destIndex + 1] = source[sourceIndex + 1];
                    dest[destIndex + 2] = source[sourceIndex + 2];
                }
            }
        }

        // Линейная фильтрация: размытие 3x3 (старый метод, переименован)
        private Bitmap ApplyLinearFilterBlur3x3(Bitmap original)
        {
            float[,] kernel = {
                { 1f/9, 1f/9, 1f/9 },
                { 1f/9, 1f/9, 1f/9 },
                { 1f/9, 1f/9, 1f/9 }
            };
            return ApplyLinearFilterWithKernel(original, kernel, 3);
        }

        // Линейная фильтрация: размытие 5x5 (более сильное)
        private Bitmap ApplyLinearFilterBlur5x5(Bitmap original)
        {
            float[,] kernel = new float[5,5];
            float weight = 1f / 25;
            for (int i = 0; i < 5; i++)
                for (int j = 0; j < 5; j++)
                    kernel[i, j] = weight;
            return ApplyLinearFilterWithKernel(original, kernel, 5);
        }

        // Линейная фильтрация: резкость (усиление краёв)
        private Bitmap ApplyLinearFilterSharpness(Bitmap original)
        {
            float[,] kernel = {
                { -1, -1, -1 },
                { -1,  9, -1 },
                { -1, -1, -1 }
            };
            return ApplyLinearFilterWithKernel(original, kernel, 3);
        }

        // Общий метод линейной фильтрации с произвольным ядром
        private Bitmap ApplyLinearFilterWithKernel(Bitmap original, float[,] kernel, int kernelSize)
        {
            int kernelRadius = kernelSize / 2;
            Bitmap result = new Bitmap(original.Width, original.Height);

            BitmapData originalData = original.LockBits(
                new Rectangle(0, 0, original.Width, original.Height),
                ImageLockMode.ReadOnly,
                PixelFormat.Format24bppRgb
            );
            BitmapData resultData = result.LockBits(
                new Rectangle(0, 0, result.Width, result.Height),
                ImageLockMode.WriteOnly,
                PixelFormat.Format24bppRgb
            );

            int bytesPerPixel = 3;
            int originalStride = originalData.Stride;
            int resultStride = resultData.Stride;

            byte[] originalBuffer = new byte[Math.Abs(originalStride) * original.Height];
            byte[] resultBuffer = new byte[Math.Abs(resultStride) * result.Height];

            Marshal.Copy(originalData.Scan0, originalBuffer, 0, originalBuffer.Length);

            for (int y = kernelRadius; y < original.Height - kernelRadius; y++)
            {
                for (int x = kernelRadius; x < original.Width - kernelRadius; x++)
                {
                    float sumR = 0, sumG = 0, sumB = 0;

                    for (int ky = -kernelRadius; ky <= kernelRadius; ky++)
                    {
                        for (int kx = -kernelRadius; kx <= kernelRadius; kx++)
                        {
                            int pixelX = x + kx;
                            int pixelY = y + ky;

                            int index = pixelY * originalStride + pixelX * bytesPerPixel;

                            float weight = kernel[ky + kernelRadius, kx + kernelRadius];

                            sumB += originalBuffer[index] * weight;
                            sumG += originalBuffer[index + 1] * weight;
                            sumR += originalBuffer[index + 2] * weight;
                        }
                    }

                    int resultIndex = y * resultStride + x * bytesPerPixel;
                    resultBuffer[resultIndex] = ClampToByte(sumB);
                    resultBuffer[resultIndex + 1] = ClampToByte(sumG);
                    resultBuffer[resultIndex + 2] = ClampToByte(sumR);
                }
            }

            CopyBorderPixels(originalBuffer, resultBuffer, original.Width, original.Height,
                            originalStride, resultStride, bytesPerPixel, kernelRadius);

            Marshal.Copy(resultBuffer, 0, resultData.Scan0, resultBuffer.Length);

            original.UnlockBits(originalData);
            result.UnlockBits(resultData);

            return result;
        }

        private byte ClampToByte(float value)
        {
            if (value < 0) return 0;
            if (value > 255) return 255;
            return (byte)value;
        }
    }
}
