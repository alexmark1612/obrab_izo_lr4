namespace ImageFilteringWinForms;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pictureBoxOriginal = new PictureBox();
        pictureBoxFiltered = new PictureBox();
        btnLoad = new Button();
        btnApply = new Button();
        btnSave = new Button();
        comboFilterType = new ComboBox();
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        statusLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)pictureBoxOriginal).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pictureBoxFiltered).BeginInit();
        SuspendLayout();
        // 
        // pictureBoxOriginal
        // 
        pictureBoxOriginal.BorderStyle = BorderStyle.FixedSingle;
        pictureBoxOriginal.Location = new Point(12, 40);
        pictureBoxOriginal.Name = "pictureBoxOriginal";
        pictureBoxOriginal.Size = new Size(400, 300);
        pictureBoxOriginal.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBoxOriginal.TabIndex = 0;
        pictureBoxOriginal.TabStop = false;
        // 
        // pictureBoxFiltered
        // 
        pictureBoxFiltered.BorderStyle = BorderStyle.FixedSingle;
        pictureBoxFiltered.Location = new Point(430, 40);
        pictureBoxFiltered.Name = "pictureBoxFiltered";
        pictureBoxFiltered.Size = new Size(400, 300);
        pictureBoxFiltered.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBoxFiltered.TabIndex = 1;
        pictureBoxFiltered.TabStop = false;
        // 
        // btnLoad
        // 
        btnLoad.Location = new Point(12, 360);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new Size(120, 40);
        btnLoad.TabIndex = 2;
        btnLoad.Text = "Загрузить изображение";
        btnLoad.UseVisualStyleBackColor = true;
        btnLoad.Click += btnLoad_Click;
        // 
        // btnApply
        // 
        btnApply.Location = new Point(150, 360);
        btnApply.Name = "btnApply";
        btnApply.Size = new Size(120, 40);
        btnApply.TabIndex = 3;
        btnApply.Text = "Применить фильтр";
        btnApply.UseVisualStyleBackColor = true;
        btnApply.Click += btnApply_Click;
        // 
        // btnSave
        // 
        btnSave.Location = new Point(288, 360);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(120, 40);
        btnSave.TabIndex = 4;
        btnSave.Text = "Сохранить результат";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += btnSave_Click;
        // 
        // comboFilterType
        //
        comboFilterType.DropDownStyle = ComboBoxStyle.DropDownList;
        comboFilterType.FormattingEnabled = true;
        comboFilterType.Items.AddRange(new object[] { "Линейная фильтрация (размытие 3x3)", "Линейная фильтрация (размытие 5x5)", "Линейная фильтрация (резкость)", "Медианная фильтрация (окно 3x3)", "Медианная фильтрация (окно 5x5)", "Медианная фильтрация (окно 7x7)" });
        comboFilterType.Location = new Point(430, 360);
        comboFilterType.Name = "comboFilterType";
        comboFilterType.Size = new Size(250, 28);
        comboFilterType.TabIndex = 5;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(12, 17);
        label1.Name = "label1";
        label1.Size = new Size(144, 20);
        label1.TabIndex = 6;
        label1.Text = "Исходное изображение";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(430, 17);
        label2.Name = "label2";
        label2.Size = new Size(163, 20);
        label2.TabIndex = 7;
        label2.Text = "Результат фильтрации";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(430, 337);
        label3.Name = "label3";
        label3.Size = new Size(103, 20);
        label3.TabIndex = 8;
        label3.Text = "Тип фильтра:";
        // 
        // statusLabel
        // 
        statusLabel.AutoSize = true;
        statusLabel.Location = new Point(12, 420);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(121, 20);
        statusLabel.TabIndex = 9;
        statusLabel.Text = "Готов к работе...";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(842, 453);
        Controls.Add(statusLabel);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(comboFilterType);
        Controls.Add(btnSave);
        Controls.Add(btnApply);
        Controls.Add(btnLoad);
        Controls.Add(pictureBoxFiltered);
        Controls.Add(pictureBoxOriginal);
        Name = "Form1";
        Text = "Лабораторная работа: линейная и медианная фильтрация";
        ((System.ComponentModel.ISupportInitialize)pictureBoxOriginal).EndInit();
        ((System.ComponentModel.ISupportInitialize)pictureBoxFiltered).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private PictureBox pictureBoxOriginal;
    private PictureBox pictureBoxFiltered;
    private Button btnLoad;
    private Button btnApply;
    private Button btnSave;
    private ComboBox comboFilterType;
    private Label label1;
    private Label label2;
    private Label label3;
    private Label statusLabel;
}
