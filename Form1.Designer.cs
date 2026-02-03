namespace Calculator_Adamhill
{
    partial class Calculator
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Calculator));
            result = new Label();
            Divied = new Button();
            CE = new Button();
            multiply = new Button();
            minus = new Button();
            seven = new Button();
            eight = new Button();
            nine = new Button();
            plus = new Button();
            four = new Button();
            five = new Button();
            six = new Button();
            three = new Button();
            one = new Button();
            two = new Button();
            butto = new Button();
            del = new Button();
            zero = new Button();
            SuspendLayout();
            // 
            // result
            // 
            result.AutoSize = true;
            result.BackColor = SystemColors.ScrollBar;
            result.Cursor = Cursors.Cross;
            result.Font = new Font("Viner Hand ITC", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            result.Location = new Point(31, 9);
            result.MinimumSize = new Size(250, 50);
            result.Name = "result";
            result.Size = new Size(250, 50);
            result.TabIndex = 0;
            result.Text = "0";
            result.TextAlign = ContentAlignment.MiddleCenter;
           
            // 
            // Divied
            // 
            Divied.BackColor = SystemColors.ScrollBar;
            Divied.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            Divied.Location = new Point(103, 92);
            Divied.Name = "Divied";
            Divied.Size = new Size(55, 55);
            Divied.TabIndex = 1;
            Divied.Text = "/";
            Divied.UseVisualStyleBackColor = false;
            Divied.Click += Divied_Click;
            // 
            // CE
            // 
            CE.BackColor = SystemColors.ScrollBar;
            CE.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            CE.Location = new Point(42, 92);
            CE.Name = "CE";
            CE.Size = new Size(55, 55);
            CE.TabIndex = 1;
            CE.Text = "CE";
            CE.UseVisualStyleBackColor = false;
            CE.Click += CE_Click;
            // 
            // multiply
            // 
            multiply.BackColor = SystemColors.ScrollBar;
            multiply.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            multiply.Location = new Point(164, 92);
            multiply.Name = "multiply";
            multiply.Size = new Size(55, 55);
            multiply.TabIndex = 1;
            multiply.Text = "*";
            multiply.UseVisualStyleBackColor = false;
            multiply.Click += multiply_Click;
            // 
            // minus
            // 
            minus.BackColor = SystemColors.ScrollBar;
            minus.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            minus.Location = new Point(225, 92);
            minus.Name = "minus";
            minus.Size = new Size(55, 55);
            minus.TabIndex = 1;
            minus.Text = "-";
            minus.UseVisualStyleBackColor = false;
            minus.Click += minus_Click;
            // 
            // seven
            // 
            seven.BackColor = SystemColors.ScrollBar;
            seven.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            seven.Location = new Point(42, 153);
            seven.Name = "seven";
            seven.Size = new Size(55, 55);
            seven.TabIndex = 1;
            seven.Text = "7";
            seven.UseVisualStyleBackColor = false;
            seven.Click += seven_Click;
            // 
            // eight
            // 
            eight.BackColor = SystemColors.ScrollBar;
            eight.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            eight.Location = new Point(103, 153);
            eight.Name = "eight";
            eight.Size = new Size(55, 55);
            eight.TabIndex = 1;
            eight.Text = "8";
            eight.UseVisualStyleBackColor = false;
            eight.Click += eight_Click;
            // 
            // nine
            // 
            nine.BackColor = SystemColors.ScrollBar;
            nine.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            nine.Location = new Point(164, 153);
            nine.Name = "nine";
            nine.Size = new Size(55, 55);
            nine.TabIndex = 1;
            nine.Text = "9";
            nine.UseVisualStyleBackColor = false;
            nine.Click += nine_Click;
            // 
            // plus
            // 
            plus.BackColor = SystemColors.ScrollBar;
            plus.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            plus.Location = new Point(225, 153);
            plus.Name = "plus";
            plus.Size = new Size(55, 123);
            plus.TabIndex = 1;
            plus.Text = "+";
            plus.UseVisualStyleBackColor = false;
            plus.Click += plus_Click;
            // 
            // four
            // 
            four.BackColor = SystemColors.ScrollBar;
            four.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            four.Location = new Point(42, 221);
            four.Name = "four";
            four.Size = new Size(55, 55);
            four.TabIndex = 1;
            four.Text = "4";
            four.UseVisualStyleBackColor = false;
            four.Click += four_Click;
            // 
            // five
            // 
            five.BackColor = SystemColors.ScrollBar;
            five.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            five.Location = new Point(103, 221);
            five.Name = "five";
            five.Size = new Size(55, 55);
            five.TabIndex = 1;
            five.Text = "5";
            five.UseVisualStyleBackColor = false;
            five.Click += five_Click;
            // 
            // six
            // 
            six.BackColor = SystemColors.ScrollBar;
            six.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            six.Location = new Point(164, 221);
            six.Name = "six";
            six.Size = new Size(55, 55);
            six.TabIndex = 1;
            six.Text = "6";
            six.UseVisualStyleBackColor = false;
            six.Click += six_Click;
            // 
            // three
            // 
            three.BackColor = SystemColors.ScrollBar;
            three.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            three.Location = new Point(164, 282);
            three.Name = "three";
            three.Size = new Size(55, 55);
            three.TabIndex = 1;
            three.Text = "3";
            three.UseVisualStyleBackColor = false;
            three.Click += three_Click;
            // 
            // one
            // 
            one.BackColor = SystemColors.ScrollBar;
            one.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            one.Location = new Point(42, 282);
            one.Name = "one";
            one.Size = new Size(55, 55);
            one.TabIndex = 1;
            one.Text = "1";
            one.UseVisualStyleBackColor = false;
            one.Click += one_Click;
            // 
            // two
            // 
            two.BackColor = SystemColors.ScrollBar;
            two.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            two.Location = new Point(103, 282);
            two.Name = "two";
            two.Size = new Size(55, 55);
            two.TabIndex = 1;
            two.Text = "2";
            two.UseVisualStyleBackColor = false;
            two.Click += two_Click;
            // 
            // butto
            // 
            butto.BackColor = SystemColors.ScrollBar;
            butto.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            butto.Location = new Point(225, 282);
            butto.Name = "butto";
            butto.Size = new Size(55, 125);
            butto.TabIndex = 1;
            butto.Text = "=";
            butto.UseVisualStyleBackColor = false;
            butto.Click += butto_Click;
            // 
            // del
            // 
            del.BackColor = SystemColors.ScrollBar;
            del.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            del.Location = new Point(164, 352);
            del.Name = "del";
            del.Size = new Size(55, 55);
            del.TabIndex = 1;
            del.Text = ".";
            del.UseVisualStyleBackColor = false;
            del.Click += del_Click;
            // 
            // zero
            // 
            zero.BackColor = SystemColors.ScrollBar;
            zero.Font = new Font("Viner Hand ITC", 14.25F, FontStyle.Bold);
            zero.Location = new Point(42, 352);
            zero.Name = "zero";
            zero.Size = new Size(116, 55);
            zero.TabIndex = 1;
            zero.Text = "0";
            zero.UseVisualStyleBackColor = false;
            zero.Click += zero_Click;
            // 
            // Calculator
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(313, 421);
            Controls.Add(plus);
            Controls.Add(nine);
            Controls.Add(eight);
            Controls.Add(butto);
            Controls.Add(two);
            Controls.Add(one);
            Controls.Add(zero);
            Controls.Add(del);
            Controls.Add(three);
            Controls.Add(six);
            Controls.Add(five);
            Controls.Add(four);
            Controls.Add(seven);
            Controls.Add(minus);
            Controls.Add(multiply);
            Controls.Add(CE);
            Controls.Add(Divied);
            Controls.Add(result);
            Name = "Calculator";
            Text = "calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label result;
        private Button Divied;
        private Button CE;
        private Button multiply;
        private Button minus;
        private Button seven;
        private Button eight;
        private Button nine;
        private Button plus;
        private Button four;
        private Button five;
        private Button six;
        private Button three;
        private Button one;
        private Button two;
        private Button butto;
        private Button del;
        private Button zero;
    }
}
