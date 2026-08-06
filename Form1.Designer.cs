namespace CrashDumpSetup;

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
        components = new System.ComponentModel.Container();
        titleLabel = new Label();
        descriptionLabel = new Label();
        statusLabel = new Label();
        detailLabel = new Label();
        toggleButton = new Button();
        customToggleButton = new Button();
        restartNoticeLabel1 = new Label();
        separator1 = new Label();
        dumpTitleLabel = new Label();
        dumpDescriptionLabel = new Label();
        dumpStatusLabel = new Label();
        dumpDetailLabel = new Label();
        autoRebootCheckBox = new CheckBox();
        dumpToggleButton = new Button();
        restartNoticeLabel2 = new Label();
        SuspendLayout();
        //
        // titleLabel
        //
        titleLabel.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold);
        titleLabel.Location = new Point(20, 20);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(440, 30);
        titleLabel.TabIndex = 0;
        //
        // descriptionLabel
        //
        descriptionLabel.Location = new Point(20, 55);
        descriptionLabel.Name = "descriptionLabel";
        descriptionLabel.Size = new Size(440, 90);
        descriptionLabel.TabIndex = 1;
        //
        // statusLabel
        //
        statusLabel.Font = new Font("Yu Gothic UI", 11F, FontStyle.Bold);
        statusLabel.Location = new Point(20, 150);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(440, 25);
        statusLabel.TabIndex = 2;
        //
        // detailLabel
        //
        detailLabel.ForeColor = SystemColors.GrayText;
        detailLabel.Location = new Point(20, 178);
        detailLabel.Name = "detailLabel";
        detailLabel.Size = new Size(440, 40);
        detailLabel.TabIndex = 4;
        //
        // toggleButton
        //
        toggleButton.Location = new Point(20, 223);
        toggleButton.Name = "toggleButton";
        toggleButton.Size = new Size(210, 36);
        toggleButton.TabIndex = 3;
        toggleButton.UseVisualStyleBackColor = true;
        toggleButton.Click += ToggleButton_Click;
        //
        // customToggleButton
        //
        customToggleButton.Location = new Point(250, 223);
        customToggleButton.Name = "customToggleButton";
        customToggleButton.Size = new Size(210, 36);
        customToggleButton.TabIndex = 14;
        customToggleButton.UseVisualStyleBackColor = true;
        customToggleButton.Click += CustomToggleButton_Click;
        //
        // restartNoticeLabel1
        //
        restartNoticeLabel1.ForeColor = Color.DarkOrange;
        restartNoticeLabel1.Location = new Point(20, 265);
        restartNoticeLabel1.Name = "restartNoticeLabel1";
        restartNoticeLabel1.Size = new Size(440, 20);
        restartNoticeLabel1.TabIndex = 12;
        //
        // separator1
        //
        separator1.BorderStyle = BorderStyle.Fixed3D;
        separator1.Location = new Point(20, 293);
        separator1.Name = "separator1";
        separator1.Size = new Size(440, 2);
        separator1.TabIndex = 5;
        //
        // dumpTitleLabel
        //
        dumpTitleLabel.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold);
        dumpTitleLabel.Location = new Point(20, 308);
        dumpTitleLabel.Name = "dumpTitleLabel";
        dumpTitleLabel.Size = new Size(440, 30);
        dumpTitleLabel.TabIndex = 6;
        //
        // dumpDescriptionLabel
        //
        dumpDescriptionLabel.Location = new Point(20, 343);
        dumpDescriptionLabel.Name = "dumpDescriptionLabel";
        dumpDescriptionLabel.Size = new Size(440, 60);
        dumpDescriptionLabel.TabIndex = 7;
        //
        // dumpStatusLabel
        //
        dumpStatusLabel.Font = new Font("Yu Gothic UI", 11F, FontStyle.Bold);
        dumpStatusLabel.Location = new Point(20, 408);
        dumpStatusLabel.Name = "dumpStatusLabel";
        dumpStatusLabel.Size = new Size(440, 25);
        dumpStatusLabel.TabIndex = 8;
        //
        // dumpDetailLabel
        //
        dumpDetailLabel.ForeColor = SystemColors.GrayText;
        dumpDetailLabel.Location = new Point(20, 438);
        dumpDetailLabel.Name = "dumpDetailLabel";
        dumpDetailLabel.Size = new Size(440, 80);
        dumpDetailLabel.TabIndex = 9;
        //
        // autoRebootCheckBox
        //
        autoRebootCheckBox.Location = new Point(20, 523);
        autoRebootCheckBox.Name = "autoRebootCheckBox";
        autoRebootCheckBox.Size = new Size(440, 24);
        autoRebootCheckBox.TabIndex = 10;
        autoRebootCheckBox.UseVisualStyleBackColor = true;
        autoRebootCheckBox.CheckedChanged += AutoRebootCheckBox_CheckedChanged;
        //
        // dumpToggleButton
        //
        dumpToggleButton.Location = new Point(20, 553);
        dumpToggleButton.Name = "dumpToggleButton";
        dumpToggleButton.Size = new Size(220, 36);
        dumpToggleButton.TabIndex = 11;
        dumpToggleButton.UseVisualStyleBackColor = true;
        dumpToggleButton.Click += DumpToggleButton_Click;
        //
        // restartNoticeLabel2
        //
        restartNoticeLabel2.ForeColor = Color.DarkOrange;
        restartNoticeLabel2.Location = new Point(20, 594);
        restartNoticeLabel2.Name = "restartNoticeLabel2";
        restartNoticeLabel2.Size = new Size(440, 20);
        restartNoticeLabel2.TabIndex = 13;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(480, 640);
        Controls.Add(restartNoticeLabel2);
        Controls.Add(dumpToggleButton);
        Controls.Add(autoRebootCheckBox);
        Controls.Add(dumpDetailLabel);
        Controls.Add(dumpStatusLabel);
        Controls.Add(dumpDescriptionLabel);
        Controls.Add(dumpTitleLabel);
        Controls.Add(separator1);
        Controls.Add(restartNoticeLabel1);
        Controls.Add(customToggleButton);
        Controls.Add(detailLabel);
        Controls.Add(toggleButton);
        Controls.Add(statusLabel);
        Controls.Add(descriptionLabel);
        Controls.Add(titleLabel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Load += Form1_Load;
        ResumeLayout(false);
    }

    #endregion

    private Label titleLabel;
    private Label descriptionLabel;
    private Label statusLabel;
    private Label detailLabel;
    private Button toggleButton;
    private Button customToggleButton;
    private Label restartNoticeLabel1;
    private Label separator1;
    private Label dumpTitleLabel;
    private Label dumpDescriptionLabel;
    private Label dumpStatusLabel;
    private Label dumpDetailLabel;
    private CheckBox autoRebootCheckBox;
    private Button dumpToggleButton;
    private Label restartNoticeLabel2;
}
