namespace proiect_PAW
{
    partial class Form7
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
            this.components = new System.ComponentModel.Container();
            this.dataGridViewR = new System.Windows.Forms.DataGridView();
            this.rezervariDataSet = new proiect_PAW.RezervariDataSet();
            this.rezervariDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rezervariDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rezervariDataSetBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewR
            // 
            this.dataGridViewR.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewR.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewR.Name = "dataGridViewR";
            this.dataGridViewR.RowHeadersWidth = 62;
            this.dataGridViewR.RowTemplate.Height = 28;
            this.dataGridViewR.Size = new System.Drawing.Size(800, 450);
            this.dataGridViewR.TabIndex = 1;
            // 
            // rezervariDataSet
            // 
            this.rezervariDataSet.DataSetName = "RezervariDataSet";
            this.rezervariDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // rezervariDataSetBindingSource
            // 
            this.rezervariDataSetBindingSource.DataSource = this.rezervariDataSet;
            this.rezervariDataSetBindingSource.Position = 0;
            // 
            // Form7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridViewR);
            this.Name = "Form7";
            this.Text = "Form7";
            this.Load += new System.EventHandler(this.Form7_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rezervariDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rezervariDataSetBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridViewR;
        private System.Windows.Forms.BindingSource rezervariDataSetBindingSource;
        private RezervariDataSet rezervariDataSet;
    }
}