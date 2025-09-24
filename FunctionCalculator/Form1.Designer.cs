namespace FunctionCalculator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelA = new System.Windows.Forms.Label();
            this.textBoxA = new System.Windows.Forms.TextBox();
            this.labelB = new System.Windows.Forms.Label();
            this.textBoxB = new System.Windows.Forms.TextBox();
            this.labelC = new System.Windows.Forms.Label();
            this.textBoxC = new System.Windows.Forms.TextBox();
            this.labelX = new System.Windows.Forms.Label();
            this.textBoxX = new System.Windows.Forms.TextBox();
            this.buttonCalculate = new System.Windows.Forms.Button();
            this.labelResult = new System.Windows.Forms.Label();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.buttonClear = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // labelA - ОШИБКА: неправильное название переменной
            this.labelA.AutoSize = true;
            this.labelA.Location = new System.Drawing.Point(20, 20);
            this.labelA.Name = "labelA";
            this.labelA.Size = new System.Drawing.Size(17, 13);
            this.labelA.Text = "a:";

            // textBoxA - ОШИБКА: неправильные координаты
            this.textBoxA.Location = new System.Drawing.Point(50, 17); // Должно быть 40
            this.textBoxA.Name = "textBoxA";
            this.textBoxA.Size = new System.Drawing.Size(100, 20);
            this.textBoxA.TabIndex = 0;

            // labelB - ОШИБКА: неправильное расположение
            this.labelB.AutoSize = true;
            this.labelB.Location = new System.Drawing.Point(170, 20); // Должно быть 160
            this.labelB.Name = "labelB";
            this.labelB.Size = new System.Drawing.Size(17, 13);
            this.labelB.Text = "b:";

            // textBoxB
            this.textBoxB.Location = new System.Drawing.Point(190, 17); // Должно быть 180
            this.textBoxB.Name = "textBoxB";
            this.textBoxB.Size = new System.Drawing.Size(100, 20);
            this.textBoxB.TabIndex = 1;

            // labelC - ОШИБКА: опечатка в тексте
            this.labelC.AutoSize = true;
            this.labelC.Location = new System.Drawing.Point(310, 20); // Должно быть 300
            this.labelC.Name = "labelC";
            this.labelC.Size = new System.Drawing.Size(17, 13);
            this.labelC.Text = "с:"; // Кириллическая 'с' вместо латинской 'c'

            // textBoxC
            this.textBoxC.Location = new System.Drawing.Point(330, 17); // Должно быть 320
            this.textBoxC.Name = "textBoxC";
            this.textBoxC.Size = new System.Drawing.Size(100, 20);
            this.textBoxC.TabIndex = 2;

            // labelX - ОШИБКА: неправильный текст
            this.labelX.AutoSize = true;
            this.labelX.Location = new System.Drawing.Point(20, 60);
            this.labelX.Name = "labelX";
            this.labelX.Size = new System.Drawing.Size(20, 13); // Неправильный размер
            this.labelX.Text = "х:"; // Кириллическая 'х'

            // textBoxX
            this.textBoxX.Location = new System.Drawing.Point(50, 57); // Должно быть 40
            this.textBoxX.Name = "textBoxX";
            this.textBoxX.Size = new System.Drawing.Size(100, 20);
            this.textBoxX.TabIndex = 3;

            // buttonCalculate - ОШИБКА: неправильный текст
            this.buttonCalculate.Location = new System.Drawing.Point(170, 55); // Должно быть 160
            this.buttonCalculate.Name = "buttonCalculate";
            this.buttonCalculate.Size = new System.Drawing.Size(130, 25); // Неправильный размер
            this.buttonCalculate.TabIndex = 4;
            this.buttonCalculate.Text = "Вычеслить F"; // Опечатка
            this.buttonCalculate.Click += new System.EventHandler(this.buttonCalculate_Click);

            // buttonClear - ОШИБКА: лишняя кнопка, не описанная в ТЗ
            this.buttonClear.Location = new System.Drawing.Point(320, 55);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(100, 25);
            this.buttonClear.TabIndex = 6;
            this.buttonClear.Text = "Очистить";
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);

            // labelResult - ОШИБКА: опечатка
            this.labelResult.AutoSize = true;
            this.labelResult.Location = new System.Drawing.Point(20, 100);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(65, 13); // Неправильный размер
            this.labelResult.Text = "Резульат:"; // Опечатка

            // textBoxResult - ОШИБКА: неправильное расположение
            this.textBoxResult.Location = new System.Drawing.Point(100, 97); // Должно быть 90
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.ReadOnly = true;
            this.textBoxResult.Size = new System.Drawing.Size(210, 20); // Неправильный размер
            this.textBoxResult.TabIndex = 5;

            // Form1 - ОШИБКА: неправильный размер окна
            this.ClientSize = new System.Drawing.Size(460, 160); // Должно быть 450, 150
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.labelA);
            this.Controls.Add(this.textBoxA);
            this.Controls.Add(this.labelB);
            this.Controls.Add(this.textBoxB);
            this.Controls.Add(this.labelC);
            this.Controls.Add(this.textBoxC);
            this.Controls.Add(this.labelX);
            this.Controls.Add(this.textBoxX);
            this.Controls.Add(this.buttonCalculate);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.textBoxResult);
            this.Name = "Form1";
            this.Text = "Калькулятор фунции F"; // Опечатка
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label labelA;
        private System.Windows.Forms.TextBox textBoxA;
        private System.Windows.Forms.Label labelB;
        private System.Windows.Forms.TextBox textBoxB;
        private System.Windows.Forms.Label labelC;
        private System.Windows.Forms.TextBox textBoxC;
        private System.Windows.Forms.Label labelX;
        private System.Windows.Forms.TextBox textBoxX;
        private System.Windows.Forms.Button buttonCalculate;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.Button buttonClear; // Лишняя переменная
    }
}