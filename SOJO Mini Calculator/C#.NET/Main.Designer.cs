using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace SOJO_Mini_Calculator
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class Main : Form
    {

        // Form overrides dispose to clean up the component list.
        [DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing && components is not null)
                {
                    components.Dispose();
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        // Required by the Windows Form Designer
        private System.ComponentModel.IContainer components;

        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.  
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            this.Zero = new System.Windows.Forms.Button();
            this.Dot = new System.Windows.Forms.Button();
            this.Equal = new System.Windows.Forms.Button();
            this.Plus = new System.Windows.Forms.Button();
            this.One = new System.Windows.Forms.Button();
            this.Two = new System.Windows.Forms.Button();
            this.Three = new System.Windows.Forms.Button();
            this.Minus = new System.Windows.Forms.Button();
            this.Four = new System.Windows.Forms.Button();
            this.Five = new System.Windows.Forms.Button();
            this.Six = new System.Windows.Forms.Button();
            this.Divide = new System.Windows.Forms.Button();
            this.Seven = new System.Windows.Forms.Button();
            this.Eight = new System.Windows.Forms.Button();
            this.Nine = new System.Windows.Forms.Button();
            this.Multiply = new System.Windows.Forms.Button();
            this.DisplayTable = new System.Windows.Forms.TableLayoutPanel();
            this.Display = new System.Windows.Forms.Label();
            this.DisplayTable.SuspendLayout();
            this.SuspendLayout();
            // 
            // Zero
            // 
            this.Zero.BackColor = System.Drawing.Color.Black;
            this.Zero.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Zero.ForeColor = System.Drawing.Color.White;
            this.Zero.Location = new System.Drawing.Point(8, 248);
            this.Zero.Name = "Zero";
            this.Zero.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.Zero.Size = new System.Drawing.Size(54, 54);
            this.Zero.TabIndex = 0;
            this.Zero.Tag = "Number";
            this.Zero.Text = "0";
            this.Zero.UseVisualStyleBackColor = false;
            this.Zero.Click += new System.EventHandler(this.NumberInput_Click);
            // 
            // Dot
            // 
            this.Dot.BackColor = System.Drawing.Color.Gainsboro;
            this.Dot.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dot.ForeColor = System.Drawing.Color.Black;
            this.Dot.Location = new System.Drawing.Point(68, 248);
            this.Dot.Name = "Dot";
            this.Dot.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.Dot.Size = new System.Drawing.Size(54, 54);
            this.Dot.TabIndex = 10;
            this.Dot.Tag = "Function";
            this.Dot.Text = ".";
            this.Dot.UseVisualStyleBackColor = false;
            this.Dot.Click += new System.EventHandler(this.DecimalInput_Click);
            // 
            // Equal
            // 
            this.Equal.BackColor = System.Drawing.Color.Gainsboro;
            this.Equal.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Equal.ForeColor = System.Drawing.Color.Black;
            this.Equal.Location = new System.Drawing.Point(128, 248);
            this.Equal.Name = "Equal";
            this.Equal.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.Equal.Size = new System.Drawing.Size(54, 54);
            this.Equal.TabIndex = 11;
            this.Equal.Tag = "Function";
            this.Equal.Text = "=";
            this.Equal.UseVisualStyleBackColor = false;
            this.Equal.Click += new System.EventHandler(this.Equal_Click);
            // 
            // Plus
            // 
            this.Plus.BackColor = System.Drawing.Color.Gainsboro;
            this.Plus.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Plus.ForeColor = System.Drawing.Color.Black;
            this.Plus.Location = new System.Drawing.Point(188, 188);
            this.Plus.Name = "Plus";
            this.Plus.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.Plus.Size = new System.Drawing.Size(54, 54);
            this.Plus.TabIndex = 13;
            this.Plus.Tag = "Function";
            this.Plus.Text = "+";
            this.Plus.UseVisualStyleBackColor = false;
            this.Plus.Click += new System.EventHandler(this.OperatorInput_Click);
            // 
            // One
            // 
            this.One.BackColor = System.Drawing.Color.Black;
            this.One.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.One.ForeColor = System.Drawing.Color.White;
            this.One.Location = new System.Drawing.Point(8, 188);
            this.One.Name = "One";
            this.One.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.One.Size = new System.Drawing.Size(54, 54);
            this.One.TabIndex = 1;
            this.One.Tag = "Number";
            this.One.Text = "1";
            this.One.UseVisualStyleBackColor = false;
            this.One.Click += new System.EventHandler(this.NumberInput_Click);
            // 
            // Two
            // 
            this.Two.BackColor = System.Drawing.Color.Black;
            this.Two.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Two.ForeColor = System.Drawing.Color.White;
            this.Two.Location = new System.Drawing.Point(68, 188);
            this.Two.Name = "Two";
            this.Two.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.Two.Size = new System.Drawing.Size(54, 54);
            this.Two.TabIndex = 2;
            this.Two.Tag = "Number";
            this.Two.Text = "2";
            this.Two.UseVisualStyleBackColor = false;
            this.Two.Click += new System.EventHandler(this.NumberInput_Click);
            // 
            // Three
            // 
            this.Three.BackColor = System.Drawing.Color.Black;
            this.Three.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Three.ForeColor = System.Drawing.Color.White;
            this.Three.Location = new System.Drawing.Point(128, 188);
            this.Three.Name = "Three";
            this.Three.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.Three.Size = new System.Drawing.Size(54, 54);
            this.Three.TabIndex = 3;
            this.Three.Tag = "Number";
            this.Three.Text = "3";
            this.Three.UseVisualStyleBackColor = false;
            this.Three.Click += new System.EventHandler(this.NumberInput_Click);
            // 
            // Minus
            // 
            this.Minus.BackColor = System.Drawing.Color.Gainsboro;
            this.Minus.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Minus.ForeColor = System.Drawing.Color.Black;
            this.Minus.Location = new System.Drawing.Point(188, 248);
            this.Minus.Name = "Minus";
            this.Minus.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.Minus.Size = new System.Drawing.Size(54, 54);
            this.Minus.TabIndex = 12;
            this.Minus.Tag = "Function";
            this.Minus.Text = "–";
            this.Minus.UseVisualStyleBackColor = false;
            this.Minus.Click += new System.EventHandler(this.OperatorInput_Click);
            // 
            // Four
            // 
            this.Four.BackColor = System.Drawing.Color.Black;
            this.Four.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Four.ForeColor = System.Drawing.Color.White;
            this.Four.Location = new System.Drawing.Point(8, 129);
            this.Four.Name = "Four";
            this.Four.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.Four.Size = new System.Drawing.Size(54, 54);
            this.Four.TabIndex = 4;
            this.Four.Tag = "Number";
            this.Four.Text = "4";
            this.Four.UseVisualStyleBackColor = false;
            this.Four.Click += new System.EventHandler(this.NumberInput_Click);
            // 
            // Five
            // 
            this.Five.BackColor = System.Drawing.Color.Black;
            this.Five.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Five.ForeColor = System.Drawing.Color.White;
            this.Five.Location = new System.Drawing.Point(68, 129);
            this.Five.Name = "Five";
            this.Five.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.Five.Size = new System.Drawing.Size(54, 54);
            this.Five.TabIndex = 5;
            this.Five.Tag = "Number";
            this.Five.Text = "5";
            this.Five.UseVisualStyleBackColor = false;
            this.Five.Click += new System.EventHandler(this.NumberInput_Click);
            // 
            // Six
            // 
            this.Six.BackColor = System.Drawing.Color.Black;
            this.Six.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Six.ForeColor = System.Drawing.Color.White;
            this.Six.Location = new System.Drawing.Point(128, 129);
            this.Six.Name = "Six";
            this.Six.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.Six.Size = new System.Drawing.Size(54, 54);
            this.Six.TabIndex = 6;
            this.Six.Tag = "Number";
            this.Six.Text = "6";
            this.Six.UseVisualStyleBackColor = false;
            this.Six.Click += new System.EventHandler(this.NumberInput_Click);
            // 
            // Divide
            // 
            this.Divide.BackColor = System.Drawing.Color.Gainsboro;
            this.Divide.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Divide.ForeColor = System.Drawing.Color.Black;
            this.Divide.Location = new System.Drawing.Point(188, 129);
            this.Divide.Name = "Divide";
            this.Divide.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.Divide.Size = new System.Drawing.Size(54, 54);
            this.Divide.TabIndex = 14;
            this.Divide.Tag = "Function";
            this.Divide.Text = "/";
            this.Divide.UseVisualStyleBackColor = false;
            this.Divide.Click += new System.EventHandler(this.OperatorInput_Click);
            // 
            // Seven
            // 
            this.Seven.BackColor = System.Drawing.Color.Black;
            this.Seven.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Seven.ForeColor = System.Drawing.Color.White;
            this.Seven.Location = new System.Drawing.Point(8, 69);
            this.Seven.Name = "Seven";
            this.Seven.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.Seven.Size = new System.Drawing.Size(54, 54);
            this.Seven.TabIndex = 7;
            this.Seven.Tag = "Number";
            this.Seven.Text = "7";
            this.Seven.UseVisualStyleBackColor = false;
            this.Seven.Click += new System.EventHandler(this.NumberInput_Click);
            // 
            // Eight
            // 
            this.Eight.BackColor = System.Drawing.Color.Black;
            this.Eight.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Eight.ForeColor = System.Drawing.Color.White;
            this.Eight.Location = new System.Drawing.Point(68, 69);
            this.Eight.Name = "Eight";
            this.Eight.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.Eight.Size = new System.Drawing.Size(54, 54);
            this.Eight.TabIndex = 8;
            this.Eight.Tag = "Number";
            this.Eight.Text = "8";
            this.Eight.UseVisualStyleBackColor = false;
            this.Eight.Click += new System.EventHandler(this.NumberInput_Click);
            // 
            // Nine
            // 
            this.Nine.BackColor = System.Drawing.Color.Black;
            this.Nine.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Nine.ForeColor = System.Drawing.Color.White;
            this.Nine.Location = new System.Drawing.Point(128, 69);
            this.Nine.Name = "Nine";
            this.Nine.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.Nine.Size = new System.Drawing.Size(54, 54);
            this.Nine.TabIndex = 9;
            this.Nine.Tag = "Number";
            this.Nine.Text = "9";
            this.Nine.UseVisualStyleBackColor = false;
            this.Nine.Click += new System.EventHandler(this.NumberInput_Click);
            // 
            // Multiply
            // 
            this.Multiply.BackColor = System.Drawing.Color.Gainsboro;
            this.Multiply.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Multiply.ForeColor = System.Drawing.Color.Black;
            this.Multiply.Location = new System.Drawing.Point(188, 69);
            this.Multiply.Name = "Multiply";
            this.Multiply.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.Multiply.Size = new System.Drawing.Size(54, 54);
            this.Multiply.TabIndex = 15;
            this.Multiply.Tag = "Function";
            this.Multiply.Text = "x";
            this.Multiply.UseVisualStyleBackColor = false;
            this.Multiply.Click += new System.EventHandler(this.OperatorInput_Click);
            // 
            // DisplayTable
            // 
            this.DisplayTable.BackColor = System.Drawing.Color.Black;
            this.DisplayTable.ColumnCount = 1;
            this.DisplayTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.DisplayTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.DisplayTable.Controls.Add(this.Display, 0, 0);
            this.DisplayTable.Location = new System.Drawing.Point(3, 5);
            this.DisplayTable.Name = "DisplayTable";
            this.DisplayTable.RowCount = 1;
            this.DisplayTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.DisplayTable.Size = new System.Drawing.Size(245, 54);
            this.DisplayTable.TabIndex = 27;
            // 
            // Display
            // 
            this.Display.AutoEllipsis = true;
            this.Display.AutoSize = true;
            this.Display.BackColor = System.Drawing.Color.Black;
            this.Display.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Display.Font = new System.Drawing.Font("Noto Sans Armenian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Display.ForeColor = System.Drawing.Color.White;
            this.Display.Location = new System.Drawing.Point(6, 6);
            this.Display.Margin = new System.Windows.Forms.Padding(6, 6, 6, 0);
            this.Display.Name = "Display";
            this.Display.Size = new System.Drawing.Size(233, 48);
            this.Display.TabIndex = 42;
            this.Display.Text = "0";
            this.Display.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(252, 311);
            this.Controls.Add(this.DisplayTable);
            this.Controls.Add(this.Multiply);
            this.Controls.Add(this.Nine);
            this.Controls.Add(this.Eight);
            this.Controls.Add(this.Seven);
            this.Controls.Add(this.Divide);
            this.Controls.Add(this.Six);
            this.Controls.Add(this.Five);
            this.Controls.Add(this.Four);
            this.Controls.Add(this.Minus);
            this.Controls.Add(this.Three);
            this.Controls.Add(this.Two);
            this.Controls.Add(this.One);
            this.Controls.Add(this.Plus);
            this.Controls.Add(this.Equal);
            this.Controls.Add(this.Dot);
            this.Controls.Add(this.Zero);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.KeyPreview = true;
            this.Name = "Main";
            this.Text = "SOJO Mini Calculator";
            this.Load += new System.EventHandler(this.Main_Load);
            this.ControlAdded += new System.Windows.Forms.ControlEventHandler(this.Main_ControlAdded);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Main_KeyDown);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Main_KeyPress);
            this.DisplayTable.ResumeLayout(false);
            this.DisplayTable.PerformLayout();
            this.ResumeLayout(false);

        }
        internal Button Zero;
        internal Button Dot;
        internal Button Equal;
        internal Button Plus;
        internal Button One;
        internal Button Two;
        internal Button Three;
        internal Button Minus;
        internal Button Four;
        internal Button Five;
        internal Button Six;
        internal Button Divide;
        internal Button Seven;
        internal Button Eight;
        internal Button Nine;
        internal Button Multiply;
        internal TableLayoutPanel DisplayTable;
        internal Label Display;

    }
}