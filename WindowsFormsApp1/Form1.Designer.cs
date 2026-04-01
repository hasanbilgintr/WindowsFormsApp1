namespace WindowsFormsApp1
{
    partial class Form1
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.table2BindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.deneme2DataSet2 = new WindowsFormsApp1.deneme2DataSet2();
            this.table2BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.deneme2DataSet = new WindowsFormsApp1.deneme2DataSet();
            this.table2TableAdapter = new WindowsFormsApp1.deneme2DataSetTableAdapters.Table2TableAdapter();
            this.deneme2DataSet1 = new WindowsFormsApp1.deneme2DataSet1();
            this.table2BindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.table2TableAdapter1 = new WindowsFormsApp1.deneme2DataSet1TableAdapters.Table2TableAdapter();
            this.table2TableAdapter2 = new WindowsFormsApp1.deneme2DataSet2TableAdapters.Table2TableAdapter();
            this.noDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.surnameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.yasDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sqlVideoDataSet = new WindowsFormsApp1.sqlVideoDataSet();
            this.table2BindingSource3 = new System.Windows.Forms.BindingSource(this.components);
            this.table2TableAdapter3 = new WindowsFormsApp1.sqlVideoDataSetTableAdapters.Table2TableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.table2BindingSource2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.deneme2DataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.table2BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.deneme2DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.deneme2DataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.table2BindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sqlVideoDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.table2BindingSource3)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.noDataGridViewTextBoxColumn,
            this.nameDataGridViewTextBoxColumn,
            this.surnameDataGridViewTextBoxColumn,
            this.yasDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.table2BindingSource3;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(800, 450);
            this.dataGridView1.TabIndex = 0;
            // 
            // table2BindingSource2
            // 
            this.table2BindingSource2.DataMember = "Table2";
            this.table2BindingSource2.DataSource = this.deneme2DataSet2;
            // 
            // deneme2DataSet2
            // 
            this.deneme2DataSet2.DataSetName = "deneme2DataSet2";
            this.deneme2DataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // table2BindingSource
            // 
            this.table2BindingSource.DataMember = "Table2";
            this.table2BindingSource.DataSource = this.deneme2DataSet;
            // 
            // deneme2DataSet
            // 
            this.deneme2DataSet.DataSetName = "deneme2DataSet";
            this.deneme2DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // table2TableAdapter
            // 
            this.table2TableAdapter.ClearBeforeFill = true;
            // 
            // deneme2DataSet1
            // 
            this.deneme2DataSet1.DataSetName = "deneme2DataSet1";
            this.deneme2DataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // table2BindingSource1
            // 
            this.table2BindingSource1.DataMember = "Table2";
            this.table2BindingSource1.DataSource = this.deneme2DataSet1;
            // 
            // table2TableAdapter1
            // 
            this.table2TableAdapter1.ClearBeforeFill = true;
            // 
            // table2TableAdapter2
            // 
            this.table2TableAdapter2.ClearBeforeFill = true;
            // 
            // noDataGridViewTextBoxColumn
            // 
            this.noDataGridViewTextBoxColumn.DataPropertyName = "no";
            this.noDataGridViewTextBoxColumn.HeaderText = "no";
            this.noDataGridViewTextBoxColumn.Name = "noDataGridViewTextBoxColumn";
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "name";
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            // 
            // surnameDataGridViewTextBoxColumn
            // 
            this.surnameDataGridViewTextBoxColumn.DataPropertyName = "surname";
            this.surnameDataGridViewTextBoxColumn.HeaderText = "surname";
            this.surnameDataGridViewTextBoxColumn.Name = "surnameDataGridViewTextBoxColumn";
            // 
            // yasDataGridViewTextBoxColumn
            // 
            this.yasDataGridViewTextBoxColumn.DataPropertyName = "yas";
            this.yasDataGridViewTextBoxColumn.HeaderText = "yas";
            this.yasDataGridViewTextBoxColumn.Name = "yasDataGridViewTextBoxColumn";
            // 
            // sqlVideoDataSet
            // 
            this.sqlVideoDataSet.DataSetName = "sqlVideoDataSet";
            this.sqlVideoDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // table2BindingSource3
            // 
            this.table2BindingSource3.DataMember = "Table2";
            this.table2BindingSource3.DataSource = this.sqlVideoDataSet;
            // 
            // table2TableAdapter3
            // 
            this.table2TableAdapter3.ClearBeforeFill = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.table2BindingSource2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.deneme2DataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.table2BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.deneme2DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.deneme2DataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.table2BindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sqlVideoDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.table2BindingSource3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private deneme2DataSet deneme2DataSet;
        private System.Windows.Forms.BindingSource table2BindingSource;
        private deneme2DataSetTableAdapters.Table2TableAdapter table2TableAdapter;
        private deneme2DataSet1 deneme2DataSet1;
        private System.Windows.Forms.BindingSource table2BindingSource1;
        private deneme2DataSet1TableAdapters.Table2TableAdapter table2TableAdapter1;
        private deneme2DataSet2 deneme2DataSet2;
        private System.Windows.Forms.BindingSource table2BindingSource2;
        private deneme2DataSet2TableAdapters.Table2TableAdapter table2TableAdapter2;
        private System.Windows.Forms.DataGridViewTextBoxColumn noDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn surnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn yasDataGridViewTextBoxColumn;
        private sqlVideoDataSet sqlVideoDataSet;
        private System.Windows.Forms.BindingSource table2BindingSource3;
        private sqlVideoDataSetTableAdapters.Table2TableAdapter table2TableAdapter3;
    }
}

