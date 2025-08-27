namespace Calculadora_basica
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btsumar = new System.Windows.Forms.Button();
            this.btrestar = new System.Windows.Forms.Button();
            this.btmultiplicar = new System.Windows.Forms.Button();
            this.btdivision = new System.Windows.Forms.Button();
            this.bteliminartodo = new System.Windows.Forms.Button();
            this.bteliminarentrada = new System.Windows.Forms.Button();
            this.btigual = new System.Windows.Forms.Button();
            this.btUNO = new System.Windows.Forms.Button();
            this.btDOS = new System.Windows.Forms.Button();
            this.btTRES = new System.Windows.Forms.Button();
            this.btCUATRO = new System.Windows.Forms.Button();
            this.btCINCO = new System.Windows.Forms.Button();
            this.btSEIS = new System.Windows.Forms.Button();
            this.btSIETE = new System.Windows.Forms.Button();
            this.btOCHO = new System.Windows.Forms.Button();
            this.btNUEVE = new System.Windows.Forms.Button();
            this.btCERO = new System.Windows.Forms.Button();
            this.btPUNTO = new System.Windows.Forms.Button();
            this.btsumarmemoria = new System.Windows.Forms.Button();
            this.btrestarmemoria = new System.Windows.Forms.Button();
            this.btvaciarmemoria = new System.Windows.Forms.Button();
            this.btmostrarmemoria = new System.Windows.Forms.Button();
            this.btrexponente = new System.Windows.Forms.Button();
            this.btraizcuadrada = new System.Windows.Forms.Button();
            this.btpi = new System.Windows.Forms.Button();
            this.btlogaritmo = new System.Windows.Forms.Button();
            this.btraizcubica = new System.Windows.Forms.Button();
            this.btseno = new System.Windows.Forms.Button();
            this.btcoseno = new System.Windows.Forms.Button();
            this.bttangente = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(12, 48);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(442, 62);
            this.textBox1.TabIndex = 0;
            // 
            // btsumar
            // 
            this.btsumar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btsumar.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btsumar.Location = new System.Drawing.Point(12, 132);
            this.btsumar.Name = "btsumar";
            this.btsumar.Size = new System.Drawing.Size(50, 53);
            this.btsumar.TabIndex = 1;
            this.btsumar.Text = "+";
            this.btsumar.UseVisualStyleBackColor = false;
            this.btsumar.Click += new System.EventHandler(this.btsumar_Click);
            // 
            // btrestar
            // 
            this.btrestar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btrestar.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btrestar.Location = new System.Drawing.Point(79, 132);
            this.btrestar.Name = "btrestar";
            this.btrestar.Size = new System.Drawing.Size(50, 53);
            this.btrestar.TabIndex = 2;
            this.btrestar.Text = "-";
            this.btrestar.UseVisualStyleBackColor = false;
            this.btrestar.Click += new System.EventHandler(this.btrestar_Click);
            // 
            // btmultiplicar
            // 
            this.btmultiplicar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btmultiplicar.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btmultiplicar.Location = new System.Drawing.Point(144, 135);
            this.btmultiplicar.Name = "btmultiplicar";
            this.btmultiplicar.Size = new System.Drawing.Size(50, 53);
            this.btmultiplicar.TabIndex = 3;
            this.btmultiplicar.Text = "*";
            this.btmultiplicar.UseVisualStyleBackColor = false;
            this.btmultiplicar.Click += new System.EventHandler(this.btmultiplicar_Click);
            // 
            // btdivision
            // 
            this.btdivision.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btdivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btdivision.Location = new System.Drawing.Point(208, 135);
            this.btdivision.Name = "btdivision";
            this.btdivision.Size = new System.Drawing.Size(50, 53);
            this.btdivision.TabIndex = 4;
            this.btdivision.Text = "/";
            this.btdivision.UseVisualStyleBackColor = false;
            this.btdivision.Click += new System.EventHandler(this.btdivision_Click);
            // 
            // bteliminartodo
            // 
            this.bteliminartodo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.bteliminartodo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bteliminartodo.Location = new System.Drawing.Point(208, 194);
            this.bteliminartodo.Name = "bteliminartodo";
            this.bteliminartodo.Size = new System.Drawing.Size(50, 53);
            this.bteliminartodo.TabIndex = 5;
            this.bteliminartodo.Text = "BA";
            this.bteliminartodo.UseVisualStyleBackColor = false;
            this.bteliminartodo.Click += new System.EventHandler(this.bteliminartodo_Click);
            // 
            // bteliminarentrada
            // 
            this.bteliminarentrada.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.bteliminarentrada.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bteliminarentrada.Location = new System.Drawing.Point(208, 256);
            this.bteliminarentrada.Name = "bteliminarentrada";
            this.bteliminarentrada.Size = new System.Drawing.Size(50, 53);
            this.bteliminarentrada.TabIndex = 6;
            this.bteliminarentrada.Text = "CE";
            this.bteliminarentrada.UseVisualStyleBackColor = false;
            this.bteliminarentrada.Click += new System.EventHandler(this.bteliminarentrada_Click);
            // 
            // btigual
            // 
            this.btigual.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btigual.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btigual.Location = new System.Drawing.Point(404, 257);
            this.btigual.Name = "btigual";
            this.btigual.Size = new System.Drawing.Size(50, 171);
            this.btigual.TabIndex = 7;
            this.btigual.Text = "=";
            this.btigual.UseVisualStyleBackColor = false;
            this.btigual.Click += new System.EventHandler(this.btigual_Click);
            // 
            // btUNO
            // 
            this.btUNO.BackColor = System.Drawing.Color.Lime;
            this.btUNO.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btUNO.Location = new System.Drawing.Point(12, 194);
            this.btUNO.Name = "btUNO";
            this.btUNO.Size = new System.Drawing.Size(50, 53);
            this.btUNO.TabIndex = 8;
            this.btUNO.Text = "1";
            this.btUNO.UseVisualStyleBackColor = false;
            this.btUNO.Click += new System.EventHandler(this.btUNO_Click);
            // 
            // btDOS
            // 
            this.btDOS.BackColor = System.Drawing.Color.Lime;
            this.btDOS.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDOS.Location = new System.Drawing.Point(79, 194);
            this.btDOS.Name = "btDOS";
            this.btDOS.Size = new System.Drawing.Size(50, 53);
            this.btDOS.TabIndex = 9;
            this.btDOS.Text = "2";
            this.btDOS.UseVisualStyleBackColor = false;
            this.btDOS.Click += new System.EventHandler(this.btDOS_Click);
            // 
            // btTRES
            // 
            this.btTRES.BackColor = System.Drawing.Color.Lime;
            this.btTRES.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btTRES.Location = new System.Drawing.Point(144, 194);
            this.btTRES.Name = "btTRES";
            this.btTRES.Size = new System.Drawing.Size(50, 53);
            this.btTRES.TabIndex = 10;
            this.btTRES.Text = "3";
            this.btTRES.UseVisualStyleBackColor = false;
            this.btTRES.Click += new System.EventHandler(this.btTRES_Click);
            // 
            // btCUATRO
            // 
            this.btCUATRO.BackColor = System.Drawing.Color.Lime;
            this.btCUATRO.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btCUATRO.Location = new System.Drawing.Point(12, 257);
            this.btCUATRO.Name = "btCUATRO";
            this.btCUATRO.Size = new System.Drawing.Size(50, 53);
            this.btCUATRO.TabIndex = 11;
            this.btCUATRO.Text = "4";
            this.btCUATRO.UseVisualStyleBackColor = false;
            this.btCUATRO.Click += new System.EventHandler(this.btCUATRO_Click);
            // 
            // btCINCO
            // 
            this.btCINCO.BackColor = System.Drawing.Color.Lime;
            this.btCINCO.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btCINCO.Location = new System.Drawing.Point(79, 257);
            this.btCINCO.Name = "btCINCO";
            this.btCINCO.Size = new System.Drawing.Size(50, 53);
            this.btCINCO.TabIndex = 12;
            this.btCINCO.Text = "5";
            this.btCINCO.UseVisualStyleBackColor = false;
            this.btCINCO.Click += new System.EventHandler(this.btCINCO_Click);
            // 
            // btSEIS
            // 
            this.btSEIS.BackColor = System.Drawing.Color.Lime;
            this.btSEIS.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSEIS.Location = new System.Drawing.Point(144, 257);
            this.btSEIS.Name = "btSEIS";
            this.btSEIS.Size = new System.Drawing.Size(50, 53);
            this.btSEIS.TabIndex = 13;
            this.btSEIS.Text = "6";
            this.btSEIS.UseVisualStyleBackColor = false;
            this.btSEIS.Click += new System.EventHandler(this.btSEIS_Click);
            // 
            // btSIETE
            // 
            this.btSIETE.BackColor = System.Drawing.Color.Lime;
            this.btSIETE.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSIETE.Location = new System.Drawing.Point(12, 316);
            this.btSIETE.Name = "btSIETE";
            this.btSIETE.Size = new System.Drawing.Size(50, 53);
            this.btSIETE.TabIndex = 14;
            this.btSIETE.Text = "7";
            this.btSIETE.UseVisualStyleBackColor = false;
            this.btSIETE.Click += new System.EventHandler(this.btSIETE_Click);
            // 
            // btOCHO
            // 
            this.btOCHO.BackColor = System.Drawing.Color.Lime;
            this.btOCHO.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btOCHO.Location = new System.Drawing.Point(79, 316);
            this.btOCHO.Name = "btOCHO";
            this.btOCHO.Size = new System.Drawing.Size(50, 53);
            this.btOCHO.TabIndex = 15;
            this.btOCHO.Text = "8";
            this.btOCHO.UseVisualStyleBackColor = false;
            this.btOCHO.Click += new System.EventHandler(this.btOCHO_Click);
            // 
            // btNUEVE
            // 
            this.btNUEVE.BackColor = System.Drawing.Color.Lime;
            this.btNUEVE.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btNUEVE.Location = new System.Drawing.Point(144, 316);
            this.btNUEVE.Name = "btNUEVE";
            this.btNUEVE.Size = new System.Drawing.Size(50, 53);
            this.btNUEVE.TabIndex = 16;
            this.btNUEVE.Text = "9";
            this.btNUEVE.UseVisualStyleBackColor = false;
            this.btNUEVE.Click += new System.EventHandler(this.btNUEVE_Click);
            // 
            // btCERO
            // 
            this.btCERO.BackColor = System.Drawing.Color.Lime;
            this.btCERO.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btCERO.Location = new System.Drawing.Point(12, 375);
            this.btCERO.Name = "btCERO";
            this.btCERO.Size = new System.Drawing.Size(117, 53);
            this.btCERO.TabIndex = 17;
            this.btCERO.Text = "0";
            this.btCERO.UseVisualStyleBackColor = false;
            this.btCERO.Click += new System.EventHandler(this.btCERO_Click);
            // 
            // btPUNTO
            // 
            this.btPUNTO.BackColor = System.Drawing.Color.Lime;
            this.btPUNTO.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btPUNTO.Location = new System.Drawing.Point(144, 375);
            this.btPUNTO.Name = "btPUNTO";
            this.btPUNTO.Size = new System.Drawing.Size(50, 53);
            this.btPUNTO.TabIndex = 18;
            this.btPUNTO.Text = ".";
            this.btPUNTO.UseVisualStyleBackColor = false;
            this.btPUNTO.Click += new System.EventHandler(this.btPUNTO_Click);
            // 
            // btsumarmemoria
            // 
            this.btsumarmemoria.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btsumarmemoria.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btsumarmemoria.Location = new System.Drawing.Point(274, 135);
            this.btsumarmemoria.Name = "btsumarmemoria";
            this.btsumarmemoria.Size = new System.Drawing.Size(50, 53);
            this.btsumarmemoria.TabIndex = 19;
            this.btsumarmemoria.Text = "M+";
            this.btsumarmemoria.UseVisualStyleBackColor = false;
            this.btsumarmemoria.Click += new System.EventHandler(this.btsumarmemoria_Click);
            // 
            // btrestarmemoria
            // 
            this.btrestarmemoria.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btrestarmemoria.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btrestarmemoria.Location = new System.Drawing.Point(274, 194);
            this.btrestarmemoria.Name = "btrestarmemoria";
            this.btrestarmemoria.Size = new System.Drawing.Size(50, 53);
            this.btrestarmemoria.TabIndex = 20;
            this.btrestarmemoria.Text = "M-";
            this.btrestarmemoria.UseVisualStyleBackColor = false;
            this.btrestarmemoria.Click += new System.EventHandler(this.btrestarmemoria_Click);
            // 
            // btvaciarmemoria
            // 
            this.btvaciarmemoria.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btvaciarmemoria.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btvaciarmemoria.Location = new System.Drawing.Point(274, 257);
            this.btvaciarmemoria.Name = "btvaciarmemoria";
            this.btvaciarmemoria.Size = new System.Drawing.Size(50, 53);
            this.btvaciarmemoria.TabIndex = 21;
            this.btvaciarmemoria.Text = "MC";
            this.btvaciarmemoria.UseVisualStyleBackColor = false;
            this.btvaciarmemoria.Click += new System.EventHandler(this.btvaciarmemoria_Click);
            // 
            // btmostrarmemoria
            // 
            this.btmostrarmemoria.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btmostrarmemoria.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btmostrarmemoria.Location = new System.Drawing.Point(274, 316);
            this.btmostrarmemoria.Name = "btmostrarmemoria";
            this.btmostrarmemoria.Size = new System.Drawing.Size(50, 53);
            this.btmostrarmemoria.TabIndex = 22;
            this.btmostrarmemoria.Text = "MR";
            this.btmostrarmemoria.UseVisualStyleBackColor = false;
            this.btmostrarmemoria.Click += new System.EventHandler(this.btmostrarmemoria_Click);
            // 
            // btrexponente
            // 
            this.btrexponente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btrexponente.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btrexponente.Location = new System.Drawing.Point(208, 316);
            this.btrexponente.Name = "btrexponente";
            this.btrexponente.Size = new System.Drawing.Size(50, 112);
            this.btrexponente.TabIndex = 23;
            this.btrexponente.Text = "^";
            this.btrexponente.UseVisualStyleBackColor = false;
            this.btrexponente.Click += new System.EventHandler(this.btrexponente_Click);
            // 
            // btraizcuadrada
            // 
            this.btraizcuadrada.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btraizcuadrada.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btraizcuadrada.Location = new System.Drawing.Point(339, 135);
            this.btraizcuadrada.Name = "btraizcuadrada";
            this.btraizcuadrada.Size = new System.Drawing.Size(50, 53);
            this.btraizcuadrada.TabIndex = 24;
            this.btraizcuadrada.Text = "√";
            this.btraizcuadrada.UseVisualStyleBackColor = false;
            this.btraizcuadrada.Click += new System.EventHandler(this.btraizcuadrada_Click);
            // 
            // btpi
            // 
            this.btpi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btpi.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btpi.Location = new System.Drawing.Point(339, 194);
            this.btpi.Name = "btpi";
            this.btpi.Size = new System.Drawing.Size(50, 53);
            this.btpi.TabIndex = 25;
            this.btpi.Text = "TT";
            this.btpi.UseVisualStyleBackColor = false;
            this.btpi.Click += new System.EventHandler(this.btpi_Click);
            // 
            // btlogaritmo
            // 
            this.btlogaritmo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btlogaritmo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btlogaritmo.Location = new System.Drawing.Point(339, 257);
            this.btlogaritmo.Name = "btlogaritmo";
            this.btlogaritmo.Size = new System.Drawing.Size(50, 53);
            this.btlogaritmo.TabIndex = 27;
            this.btlogaritmo.Text = "Log";
            this.btlogaritmo.UseVisualStyleBackColor = false;
            this.btlogaritmo.Click += new System.EventHandler(this.btlogaritmo_Click);
            // 
            // btraizcubica
            // 
            this.btraizcubica.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btraizcubica.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btraizcubica.Location = new System.Drawing.Point(339, 316);
            this.btraizcubica.Name = "btraizcubica";
            this.btraizcubica.Size = new System.Drawing.Size(50, 53);
            this.btraizcubica.TabIndex = 28;
            this.btraizcubica.Text = "∛";
            this.btraizcubica.UseVisualStyleBackColor = false;
            this.btraizcubica.Click += new System.EventHandler(this.btraizcubica_Click);
            // 
            // btseno
            // 
            this.btseno.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btseno.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btseno.Location = new System.Drawing.Point(339, 375);
            this.btseno.Name = "btseno";
            this.btseno.Size = new System.Drawing.Size(50, 53);
            this.btseno.TabIndex = 29;
            this.btseno.Text = "SIN";
            this.btseno.UseVisualStyleBackColor = false;
            this.btseno.Click += new System.EventHandler(this.btseno_Click);
            // 
            // btcoseno
            // 
            this.btcoseno.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btcoseno.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btcoseno.Location = new System.Drawing.Point(404, 135);
            this.btcoseno.Name = "btcoseno";
            this.btcoseno.Size = new System.Drawing.Size(50, 112);
            this.btcoseno.TabIndex = 30;
            this.btcoseno.Text = "COS";
            this.btcoseno.UseVisualStyleBackColor = false;
            this.btcoseno.Click += new System.EventHandler(this.btcoseno_Click);
            // 
            // bttangente
            // 
            this.bttangente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.bttangente.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bttangente.Location = new System.Drawing.Point(274, 376);
            this.bttangente.Name = "bttangente";
            this.bttangente.Size = new System.Drawing.Size(50, 52);
            this.bttangente.TabIndex = 31;
            this.bttangente.Text = "TAN";
            this.bttangente.UseVisualStyleBackColor = false;
            this.bttangente.Click += new System.EventHandler(this.bttangente_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(161, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 25);
            this.label1.TabIndex = 32;
            this.label1.Text = "Programa ya";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(465, 449);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bttangente);
            this.Controls.Add(this.btcoseno);
            this.Controls.Add(this.btseno);
            this.Controls.Add(this.btraizcubica);
            this.Controls.Add(this.btlogaritmo);
            this.Controls.Add(this.btpi);
            this.Controls.Add(this.btraizcuadrada);
            this.Controls.Add(this.btrexponente);
            this.Controls.Add(this.btmostrarmemoria);
            this.Controls.Add(this.btvaciarmemoria);
            this.Controls.Add(this.btrestarmemoria);
            this.Controls.Add(this.btsumarmemoria);
            this.Controls.Add(this.btPUNTO);
            this.Controls.Add(this.btCERO);
            this.Controls.Add(this.btNUEVE);
            this.Controls.Add(this.btOCHO);
            this.Controls.Add(this.btSIETE);
            this.Controls.Add(this.btSEIS);
            this.Controls.Add(this.btCINCO);
            this.Controls.Add(this.btCUATRO);
            this.Controls.Add(this.btTRES);
            this.Controls.Add(this.btDOS);
            this.Controls.Add(this.btUNO);
            this.Controls.Add(this.btigual);
            this.Controls.Add(this.bteliminarentrada);
            this.Controls.Add(this.bteliminartodo);
            this.Controls.Add(this.btdivision);
            this.Controls.Add(this.btmultiplicar);
            this.Controls.Add(this.btrestar);
            this.Controls.Add(this.btsumar);
            this.Controls.Add(this.textBox1);
            this.Name = "Form1";
            this.Text = "Calculadora";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btsumar;
        private System.Windows.Forms.Button btrestar;
        private System.Windows.Forms.Button btmultiplicar;
        private System.Windows.Forms.Button btdivision;
        private System.Windows.Forms.Button bteliminartodo;
        private System.Windows.Forms.Button bteliminarentrada;
        private System.Windows.Forms.Button btigual;
        private System.Windows.Forms.Button btUNO;
        private System.Windows.Forms.Button btDOS;
        private System.Windows.Forms.Button btTRES;
        private System.Windows.Forms.Button btCUATRO;
        private System.Windows.Forms.Button btCINCO;
        private System.Windows.Forms.Button btSEIS;
        private System.Windows.Forms.Button btSIETE;
        private System.Windows.Forms.Button btOCHO;
        private System.Windows.Forms.Button btNUEVE;
        private System.Windows.Forms.Button btCERO;
        private System.Windows.Forms.Button btPUNTO;
        private System.Windows.Forms.Button btsumarmemoria;
        private System.Windows.Forms.Button btrestarmemoria;
        private System.Windows.Forms.Button btvaciarmemoria;
        private System.Windows.Forms.Button btmostrarmemoria;
        private System.Windows.Forms.Button btrexponente;
        private System.Windows.Forms.Button btraizcuadrada;
        private System.Windows.Forms.Button btpi;
        private System.Windows.Forms.Button btlogaritmo;
        private System.Windows.Forms.Button btraizcubica;
        private System.Windows.Forms.Button btseno;
        private System.Windows.Forms.Button btcoseno;
        private System.Windows.Forms.Button bttangente;
        private System.Windows.Forms.Label label1;
    }
}

