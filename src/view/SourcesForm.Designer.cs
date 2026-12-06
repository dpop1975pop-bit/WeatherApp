namespace WeatherApp.view
{
    partial class SourcesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridViewSources = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSources)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewSources
            // 
            this.dataGridViewSources.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSources.Location = new System.Drawing.Point(100, 63);
            this.dataGridViewSources.Name = "dataGridViewSources";
            this.dataGridViewSources.RowHeadersWidth = 51;
            this.dataGridViewSources.RowTemplate.Height = 24;
            this.dataGridViewSources.Size = new System.Drawing.Size(577, 328);
            this.dataGridViewSources.TabIndex = 0;
            this.dataGridViewSources.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewSources_CellDoubleClick);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridViewSources);
            this.Name = "Form2";
            this.Text = "Источники погоды";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSources)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewSources;
    }
}