/* Setup.cs
 * 
 * 
 * File created on: 17.07.2006
 * Version        : 0.1
 * 
 * 
 * Copyright (C) 2006 Andreas Groß (contact: sinusarts@gmx.net)
 * 
 * This program is free software; you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation; either version 2 of the License, or
 * (at your option) any later version.
 * 	
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program; if not, write to the Free Software
 * Foundation, Inc., 59 Temple Place, Suite 330, Boston, MA  02111-1307  USA
 */

namespace FileExplorer
{
  partial class Setup : System.Windows.Forms.Form
  {
    /// <summary>
    /// Designer variable used to keep track of non-visual components.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Disposes resources used by the form.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (components != null)
        {
          components.Dispose();
        }
      }
      base.Dispose(disposing);
    }

    /// <summary>
    /// This method is required for Windows Forms designer support.
    /// Do not change the method contents inside the source code editor. The Forms designer might
    /// not be able to load this method if it was changed manually.
    /// </summary>
    private void InitializeComponent()
    {
      this.btnApply = new System.Windows.Forms.Button();
      this.btnCancel = new System.Windows.Forms.Button();
      this.btnOK = new System.Windows.Forms.Button();
      this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
      this.LibVersion = new System.Windows.Forms.Label();
      this.VarVersion = new System.Windows.Forms.Label();
      this.tabControl1 = new System.Windows.Forms.TabControl();
      this.tabPage1 = new System.Windows.Forms.TabPage();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.btnBrowseRightMenu = new System.Windows.Forms.Button();
      this.btnBrowseLeftMenu = new System.Windows.Forms.Button();
      this.textBoxFolderRightMenu = new System.Windows.Forms.TextBox();
      this.textBoxFolderLeftMenu = new System.Windows.Forms.TextBox();
      this.labelRight = new System.Windows.Forms.Label();
      this.labelLeft = new System.Windows.Forms.Label();
      this.lstOptions = new System.Windows.Forms.CheckedListBox();
      this.tabPage2 = new System.Windows.Forms.TabPage();
      this.groupBox2 = new System.Windows.Forms.GroupBox();
      this.label6 = new System.Windows.Forms.Label();
      this.label4 = new System.Windows.Forms.Label();
      this.label3 = new System.Windows.Forms.Label();
      this.label2 = new System.Windows.Forms.Label();
      this.label1 = new System.Windows.Forms.Label();
      this.label13 = new System.Windows.Forms.Label();
      this.label8 = new System.Windows.Forms.Label();
      this.label5 = new System.Windows.Forms.Label();
      this.label7 = new System.Windows.Forms.Label();
      this.tabControl1.SuspendLayout();
      this.tabPage1.SuspendLayout();
      this.groupBox1.SuspendLayout();
      this.tabPage2.SuspendLayout();
      this.groupBox2.SuspendLayout();
      this.SuspendLayout();
      // 
      // btnApply
      // 
      this.btnApply.Location = new System.Drawing.Point(574, 477);
      this.btnApply.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.btnApply.Name = "btnApply";
      this.btnApply.Size = new System.Drawing.Size(148, 38);
      this.btnApply.TabIndex = 1;
      this.btnApply.Text = "&Apply";
      this.btnApply.UseVisualStyleBackColor = true;
      this.btnApply.Click += new System.EventHandler(this.BtnApplyClick);
      // 
      // btnCancel
      // 
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point(417, 477);
      this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(148, 38);
      this.btnCancel.TabIndex = 2;
      this.btnCancel.Text = "&Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler(this.BtnCancelClick);
      // 
      // btnOK
      // 
      this.btnOK.Location = new System.Drawing.Point(260, 477);
      this.btnOK.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.btnOK.Name = "btnOK";
      this.btnOK.Size = new System.Drawing.Size(148, 38);
      this.btnOK.TabIndex = 3;
      this.btnOK.Text = "&OK";
      this.btnOK.UseVisualStyleBackColor = true;
      this.btnOK.Click += new System.EventHandler(this.BtnOKClick);
      // 
      // openFileDialog1
      // 
      this.openFileDialog1.FileName = "openFileDialog1";
      // 
      // LibVersion
      // 
      this.LibVersion.AutoSize = true;
      this.LibVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.LibVersion.Location = new System.Drawing.Point(14, 486);
      this.LibVersion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.LibVersion.Name = "LibVersion";
      this.LibVersion.Size = new System.Drawing.Size(85, 20);
      this.LibVersion.TabIndex = 19;
      this.LibVersion.Text = "Version :";
      // 
      // VarVersion
      // 
      this.VarVersion.AutoSize = true;
      this.VarVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.VarVersion.Location = new System.Drawing.Point(108, 486);
      this.VarVersion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.VarVersion.Name = "VarVersion";
      this.VarVersion.Size = new System.Drawing.Size(35, 20);
      this.VarVersion.TabIndex = 20;
      this.VarVersion.Text = "ver";
      // 
      // tabControl1
      // 
      this.tabControl1.Controls.Add(this.tabPage1);
      this.tabControl1.Controls.Add(this.tabPage2);
      this.tabControl1.Location = new System.Drawing.Point(-2, -2);
      this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.tabControl1.Name = "tabControl1";
      this.tabControl1.SelectedIndex = 0;
      this.tabControl1.Size = new System.Drawing.Size(747, 469);
      this.tabControl1.TabIndex = 0;
      this.tabControl1.Tag = "";
      // 
      // tabPage1
      // 
      this.tabPage1.Controls.Add(this.groupBox1);
      this.tabPage1.Controls.Add(this.lstOptions);
      this.tabPage1.Location = new System.Drawing.Point(4, 29);
      this.tabPage1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.tabPage1.Name = "tabPage1";
      this.tabPage1.Size = new System.Drawing.Size(739, 436);
      this.tabPage1.TabIndex = 0;
      this.tabPage1.Text = "Configuration";
      this.tabPage1.UseVisualStyleBackColor = true;
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.btnBrowseRightMenu);
      this.groupBox1.Controls.Add(this.btnBrowseLeftMenu);
      this.groupBox1.Controls.Add(this.textBoxFolderRightMenu);
      this.groupBox1.Controls.Add(this.textBoxFolderLeftMenu);
      this.groupBox1.Controls.Add(this.labelRight);
      this.groupBox1.Controls.Add(this.labelLeft);
      this.groupBox1.Location = new System.Drawing.Point(14, 245);
      this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.groupBox1.Size = new System.Drawing.Size(712, 166);
      this.groupBox1.TabIndex = 16;
      this.groupBox1.TabStop = false;
      // 
      // btnBrowseRightMenu
      // 
      this.btnBrowseRightMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
      this.btnBrowseRightMenu.Location = new System.Drawing.Point(596, 115);
      this.btnBrowseRightMenu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.btnBrowseRightMenu.Name = "btnBrowseRightMenu";
      this.btnBrowseRightMenu.Size = new System.Drawing.Size(111, 31);
      this.btnBrowseRightMenu.TabIndex = 21;
      this.btnBrowseRightMenu.Text = "Browse";
      this.btnBrowseRightMenu.UseVisualStyleBackColor = true;
      this.btnBrowseRightMenu.Click += new System.EventHandler(this.btnBrowseRightMenu_Click);
      // 
      // btnBrowseLeftMenu
      // 
      this.btnBrowseLeftMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
      this.btnBrowseLeftMenu.Location = new System.Drawing.Point(596, 45);
      this.btnBrowseLeftMenu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.btnBrowseLeftMenu.Name = "btnBrowseLeftMenu";
      this.btnBrowseLeftMenu.Size = new System.Drawing.Size(111, 31);
      this.btnBrowseLeftMenu.TabIndex = 20;
      this.btnBrowseLeftMenu.Text = "Browse";
      this.btnBrowseLeftMenu.UseVisualStyleBackColor = true;
      this.btnBrowseLeftMenu.Click += new System.EventHandler(this.btnBrowseLeftMenu_Click);
      // 
      // textBoxFolderRightMenu
      // 
      this.textBoxFolderRightMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.textBoxFolderRightMenu.Location = new System.Drawing.Point(14, 115);
      this.textBoxFolderRightMenu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.textBoxFolderRightMenu.Name = "textBoxFolderRightMenu";
      this.textBoxFolderRightMenu.ReadOnly = true;
      this.textBoxFolderRightMenu.Size = new System.Drawing.Size(565, 26);
      this.textBoxFolderRightMenu.TabIndex = 19;
      // 
      // textBoxFolderLeftMenu
      // 
      this.textBoxFolderLeftMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.textBoxFolderLeftMenu.Location = new System.Drawing.Point(14, 45);
      this.textBoxFolderLeftMenu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.textBoxFolderLeftMenu.Name = "textBoxFolderLeftMenu";
      this.textBoxFolderLeftMenu.ReadOnly = true;
      this.textBoxFolderLeftMenu.Size = new System.Drawing.Size(565, 26);
      this.textBoxFolderLeftMenu.TabIndex = 18;
      // 
      // labelRight
      // 
      this.labelRight.AutoSize = true;
      this.labelRight.Location = new System.Drawing.Point(9, 91);
      this.labelRight.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.labelRight.Name = "labelRight";
      this.labelRight.Size = new System.Drawing.Size(215, 20);
      this.labelRight.TabIndex = 16;
      this.labelRight.Text = "Default folder for right menu :";
      // 
      // labelLeft
      // 
      this.labelLeft.AutoSize = true;
      this.labelLeft.Location = new System.Drawing.Point(9, 20);
      this.labelLeft.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.labelLeft.Name = "labelLeft";
      this.labelLeft.Size = new System.Drawing.Size(206, 20);
      this.labelLeft.TabIndex = 17;
      this.labelLeft.Text = "Default folder for left menu :";
      // 
      // lstOptions
      // 
      this.lstOptions.FormattingEnabled = true;
      this.lstOptions.Location = new System.Drawing.Point(18, 6);
      this.lstOptions.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.lstOptions.Name = "lstOptions";
      this.lstOptions.Size = new System.Drawing.Size(703, 234);
      this.lstOptions.TabIndex = 9;
      // 
      // tabPage2
      // 
      this.tabPage2.Controls.Add(this.groupBox2);
      this.tabPage2.Location = new System.Drawing.Point(4, 29);
      this.tabPage2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.tabPage2.Name = "tabPage2";
      this.tabPage2.Size = new System.Drawing.Size(739, 436);
      this.tabPage2.TabIndex = 0;
      this.tabPage2.Text = "About";
      this.tabPage2.UseVisualStyleBackColor = true;
      // 
      // groupBox2
      // 
      this.groupBox2.Controls.Add(this.label7);
      this.groupBox2.Controls.Add(this.label6);
      this.groupBox2.Controls.Add(this.label4);
      this.groupBox2.Controls.Add(this.label3);
      this.groupBox2.Controls.Add(this.label2);
      this.groupBox2.Controls.Add(this.label1);
      this.groupBox2.Controls.Add(this.label13);
      this.groupBox2.Controls.Add(this.label8);
      this.groupBox2.Controls.Add(this.label5);
      this.groupBox2.Location = new System.Drawing.Point(4, 5);
      this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.groupBox2.Name = "groupBox2";
      this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.groupBox2.Size = new System.Drawing.Size(726, 408);
      this.groupBox2.TabIndex = 0;
      this.groupBox2.TabStop = false;
      // 
      // label6
      // 
      this.label6.AutoSize = true;
      this.label6.Location = new System.Drawing.Point(10, 260);
      this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.label6.Name = "label6";
      this.label6.Size = new System.Drawing.Size(200, 20);
      this.label6.TabIndex = 26;
      this.label6.Text = "- Polish translation by djLyli.";
      // 
      // label4
      // 
      this.label4.AutoSize = true;
      this.label4.Location = new System.Drawing.Point(10, 230);
      this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size(275, 20);
      this.label4.TabIndex = 25;
      this.label4.Text = "- Dutch translation by powermarcel10.";
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point(10, 200);
      this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(447, 20);
      this.label3.TabIndex = 24;
      this.label3.Text = "- German translation by Andrew Domarkas, updated fischy667";
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(10, 170);
      this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(232, 20);
      this.label2.TabIndex = 23;
      this.label2.Text = "- Danish translation by 1stdead.";
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(10, 140);
      this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(303, 20);
      this.label1.TabIndex = 22;
      this.label1.Text = "- SilentException for plugin enhancement.";
      // 
      // label13
      // 
      this.label13.AutoSize = true;
      this.label13.Location = new System.Drawing.Point(10, 110);
      this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.label13.Name = "label13";
      this.label13.Size = new System.Drawing.Size(149, 20);
      this.label13.TabIndex = 21;
      this.label13.Text = "- -ltb- for graphisms.";
      // 
      // label8
      // 
      this.label8.AutoSize = true;
      this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.label8.Location = new System.Drawing.Point(9, 69);
      this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.label8.Name = "label8";
      this.label8.Size = new System.Drawing.Size(103, 20);
      this.label8.TabIndex = 20;
      this.label8.Text = "Thanks to :";
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.label5.Location = new System.Drawing.Point(272, 25);
      this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size(164, 29);
      this.label5.TabIndex = 19;
      this.label5.Text = "File Explorer";
      // 
      // label7
      // 
      this.label7.AutoSize = true;
      this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.label7.Location = new System.Drawing.Point(10, 373);
      this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.label7.Name = "label7";
      this.label7.Size = new System.Drawing.Size(455, 20);
      this.label7.TabIndex = 27;
      this.label7.Text = "Special thanks to catavolt for his work in PVHD skin.";
      // 
      // Setup
      // 
      this.AcceptButton = this.btnOK;
      this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnCancel;
      this.ClientSize = new System.Drawing.Size(741, 525);
      this.Controls.Add(this.tabControl1);
      this.Controls.Add(this.VarVersion);
      this.Controls.Add(this.LibVersion);
      this.Controls.Add(this.btnOK);
      this.Controls.Add(this.btnCancel);
      this.Controls.Add(this.btnApply);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "Setup";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Setup";
      this.tabControl1.ResumeLayout(false);
      this.tabPage1.ResumeLayout(false);
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.tabPage2.ResumeLayout(false);
      this.groupBox2.ResumeLayout(false);
      this.groupBox2.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

    }
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnApply;
    private System.Windows.Forms.Button btnOK;
    private System.Windows.Forms.OpenFileDialog openFileDialog1;
    private System.Windows.Forms.Label LibVersion;
    public System.Windows.Forms.Label VarVersion;
    private System.Windows.Forms.TabControl tabControl1;
    private System.Windows.Forms.TabPage tabPage1;
    private System.Windows.Forms.TabPage tabPage2;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.Button btnBrowseRightMenu;
    private System.Windows.Forms.Button btnBrowseLeftMenu;
    private System.Windows.Forms.TextBox textBoxFolderRightMenu;
    private System.Windows.Forms.TextBox textBoxFolderLeftMenu;
    private System.Windows.Forms.Label labelRight;
    private System.Windows.Forms.Label labelLeft;
    private System.Windows.Forms.CheckedListBox lstOptions;
    private System.Windows.Forms.GroupBox groupBox2;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label13;
    private System.Windows.Forms.Label label8;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label7;
  }
}
