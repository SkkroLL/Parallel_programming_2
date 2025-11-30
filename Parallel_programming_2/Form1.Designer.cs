using System.Drawing;
using System.Windows.Forms;
using System;

namespace Parallel_programming_2
{
    partial class Form1
    {


        private System.ComponentModel.IContainer components = null;
        private TextBox txtOriginal;
        private TextBox txtOutput;
        private TextBox txtSearchValue;
        private Button btnProcess;
        private Button btnGenerateNew;
        private Label label1;
        private Label label2;
        private Label label3;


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
            this.txtOriginal = new TextBox();
            this.txtOutput = new TextBox();
            this.txtSearchValue = new TextBox();
            this.btnProcess = new Button();
            this.btnGenerateNew = new Button();
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();

            // Form1
            this.ClientSize = new Size(500, 450);
            this.Text = "Задание 5 - Continuation Tasks";

            // label1
            this.label1.Location = new Point(20, 20);
            this.label1.Size = new Size(200, 20);
            this.label1.Text = "Исходный массив:";

            // txtOriginal
            this.txtOriginal.Location = new Point(20, 45);
            this.txtOriginal.Size = new Size(460, 20);
            this.txtOriginal.ReadOnly = true;

            // label2
            this.label2.Location = new Point(20, 80);
            this.label2.Size = new Size(200, 20);
            this.label2.Text = "Число для поиска:";

            // txtSearchValue
            this.txtSearchValue.Location = new Point(150, 80);
            this.txtSearchValue.Size = new Size(80, 20);
            this.txtSearchValue.Text = "5";

            // btnProcess
            this.btnProcess.Location = new Point(250, 75);
            this.btnProcess.Size = new Size(110, 30);
            this.btnProcess.Text = "Обработать";
            this.btnProcess.Click += new EventHandler(this.btnProcess_Click);

            // btnGenerateNew
            this.btnGenerateNew.Location = new Point(370, 75);
            this.btnGenerateNew.Size = new Size(110, 30);
            this.btnGenerateNew.Text = "Новый массив";
            this.btnGenerateNew.Click += new EventHandler(this.btnGenerateNew_Click);

            // label3
            this.label3.Location = new Point(20, 120);
            this.label3.Size = new Size(200, 20);
            this.label3.Text = "Процесс обработки:";

            // txtOutput
            this.txtOutput.Location = new Point(20, 145);
            this.txtOutput.Multiline = true;
            this.txtOutput.ScrollBars = ScrollBars.Vertical;
            this.txtOutput.Size = new Size(460, 280);
            this.txtOutput.ReadOnly = true;

            this.Controls.AddRange(new Control[] {
            this.txtOriginal, this.txtOutput, this.txtSearchValue,
            this.btnProcess, this.btnGenerateNew, this.label1,
            this.label2, this.label3
        });
        }
        #region Код, автоматически созданный конструктором форм Windows

        #endregion
    }
}

