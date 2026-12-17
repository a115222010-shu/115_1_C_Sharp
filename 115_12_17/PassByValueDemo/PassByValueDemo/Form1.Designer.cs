namespace PassByValueDemo
{
    partial class Form1
    {
        private System.Windows.Forms.Label originalValueLabel;
        private System.Windows.Forms.TextBox txtOriginalValue;
        private System.Windows.Forms.Label modifiedValueLabel;
        private System.Windows.Forms.Label modifiedValueOutputLabel;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Label modifyingValueLabel;

        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.originalValueLabel = new System.Windows.Forms.Label();
            this.txtOriginalValue = new System.Windows.Forms.TextBox();
            this.modifiedValueLabel = new System.Windows.Forms.Label();
            this.modifiedValueOutputLabel = new System.Windows.Forms.Label();
            this.startButton = new System.Windows.Forms.Button();
            this.modifyingValueLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // originalValueLabel
            // 
            this.originalValueLabel.AutoSize = true;
            this.originalValueLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.originalValueLabel.Location = new System.Drawing.Point(117, 48);
            this.originalValueLabel.Name = "originalValueLabel";
            this.originalValueLabel.Size = new System.Drawing.Size(200, 46);
            this.originalValueLabel.TabIndex = 0;
            this.originalValueLabel.Text = "原本的值：";
            // 
            // txtOriginalValue
            // 
            this.txtOriginalValue.Font = new System.Drawing.Font("Microsoft JhengHei UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.txtOriginalValue.Location = new System.Drawing.Point(306, 45);
            this.txtOriginalValue.Name = "txtOriginalValue";
            this.txtOriginalValue.Size = new System.Drawing.Size(299, 53);
            this.txtOriginalValue.TabIndex = 1;
            // 
            // modifiedValueLabel
            // 
            this.modifiedValueLabel.AutoSize = true;
            this.modifiedValueLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.modifiedValueLabel.Location = new System.Drawing.Point(45, 202);
            this.modifiedValueLabel.Name = "modifiedValueLabel";
            this.modifiedValueLabel.Size = new System.Drawing.Size(272, 46);
            this.modifiedValueLabel.TabIndex = 2;
            this.modifiedValueLabel.Text = "修改過後的值：";
            // 
            // modifiedValueOutputLabel
            // 
            this.modifiedValueOutputLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.modifiedValueOutputLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.modifiedValueOutputLabel.Location = new System.Drawing.Point(306, 209);
            this.modifiedValueOutputLabel.Name = "modifiedValueOutputLabel";
            this.modifiedValueOutputLabel.Size = new System.Drawing.Size(299, 39);
            this.modifiedValueOutputLabel.TabIndex = 3;
            // 
            // startButton
            // 
            this.startButton.Font = new System.Drawing.Font("Microsoft JhengHei UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.startButton.Location = new System.Drawing.Point(251, 290);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(120, 50);
            this.startButton.TabIndex = 4;
            this.startButton.Text = "開始";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // modifyingValueLabel
            // 
            this.modifyingValueLabel.AutoSize = true;
            this.modifyingValueLabel.Font = new System.Drawing.Font("Microsoft JhengHei UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.modifyingValueLabel.Location = new System.Drawing.Point(81, 132);
            this.modifyingValueLabel.Name = "modifyingValueLabel";
            this.modifyingValueLabel.Size = new System.Drawing.Size(236, 46);
            this.modifyingValueLabel.TabIndex = 5;
            this.modifyingValueLabel.Text = "修改中的值：";
            this.modifyingValueLabel.Click += new System.EventHandler(this.modifyingValueLabel_Click);
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft JhengHei UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(306, 139);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(299, 39);
            this.label1.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(658, 370);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.modifyingValueLabel);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.modifiedValueOutputLabel);
            this.Controls.Add(this.modifiedValueLabel);
            this.Controls.Add(this.txtOriginalValue);
            this.Controls.Add(this.originalValueLabel);
            this.Name = "Form1";
            this.Text = "Pass By Value Demo";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
    }
}

