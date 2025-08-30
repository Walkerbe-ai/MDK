
namespace TextEdit
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.создатьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.открытьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сохранитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сохранитьКакToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.вырезатьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.копироватьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.вставитьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.оПрограммеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.pToolBar = new System.Windows.Forms.ToolStrip();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.вырезатьToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.копироватьToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.вставитьToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.bFileNew = new System.Windows.Forms.ToolStripButton();
            this.bFileOpen = new System.Windows.Forms.ToolStripButton();
            this.bFileSave = new System.Windows.Forms.ToolStripButton();
            this.bFileClose = new System.Windows.Forms.ToolStripButton();
            this.bCut = new System.Windows.Forms.ToolStripButton();
            this.bCopy = new System.Windows.Forms.ToolStripButton();
            this.bPaste = new System.Windows.Forms.ToolStripButton();
            this.bHelp = new System.Windows.Forms.ToolStripButton();
            this.bAlignmentL = new System.Windows.Forms.ToolStripButton();
            this.bLlignmentC = new System.Windows.Forms.ToolStripButton();
            this.bAlignmentR = new System.Windows.Forms.ToolStripButton();
            this.bBold = new System.Windows.Forms.ToolStripButton();
            this.bItalic = new System.Windows.Forms.ToolStripButton();
            this.bUnderline = new System.Windows.Forms.ToolStripButton();
            this.button1 = new System.Windows.Forms.ToolStripButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.openFD = new System.Windows.Forms.OpenFileDialog();
            this.saveFD = new System.Windows.Forms.SaveFileDialog();
            this.menuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.pToolBar.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem,
            this.toolStripMenuItem1});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.создатьToolStripMenuItem,
            this.открытьToolStripMenuItem,
            this.сохранитьToolStripMenuItem,
            this.сохранитьКакToolStripMenuItem,
            this.toolStripSeparator1,
            this.выходToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // создатьToolStripMenuItem
            // 
            this.создатьToolStripMenuItem.Name = "создатьToolStripMenuItem";
            this.создатьToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.создатьToolStripMenuItem.Text = "Созд&ать";
            this.создатьToolStripMenuItem.Click += new System.EventHandler(this.создатьToolStripMenuItem_Click);
            // 
            // открытьToolStripMenuItem
            // 
            this.открытьToolStripMenuItem.Name = "открытьToolStripMenuItem";
            this.открытьToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.открытьToolStripMenuItem.Text = "&Открыть...";
            this.открытьToolStripMenuItem.Click += new System.EventHandler(this.открытьToolStripMenuItem_Click);
            // 
            // сохранитьToolStripMenuItem
            // 
            this.сохранитьToolStripMenuItem.Name = "сохранитьToolStripMenuItem";
            this.сохранитьToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.сохранитьToolStripMenuItem.Text = "&Сохранить";
            this.сохранитьToolStripMenuItem.Click += new System.EventHandler(this.сохранитьToolStripMenuItem_Click);
            // 
            // сохранитьКакToolStripMenuItem
            // 
            this.сохранитьКакToolStripMenuItem.Name = "сохранитьКакToolStripMenuItem";
            this.сохранитьКакToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.сохранитьКакToolStripMenuItem.Text = "Сохранить &как...";
            this.сохранитьКакToolStripMenuItem.Click += new System.EventHandler(this.сохранитьКакToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(221, 6);
            // 
            // выходToolStripMenuItem
            // 
            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.выходToolStripMenuItem.Text = "В&ыход";
            this.выходToolStripMenuItem.Click += new System.EventHandler(this.выходToolStripMenuItem_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.вырезатьToolStripMenuItem,
            this.копироватьToolStripMenuItem,
            this.вставитьToolStripMenuItem});
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(49, 24);
            this.editToolStripMenuItem.Text = "&Edit";
            // 
            // вырезатьToolStripMenuItem
            // 
            this.вырезатьToolStripMenuItem.Name = "вырезатьToolStripMenuItem";
            this.вырезатьToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
            this.вырезатьToolStripMenuItem.Size = new System.Drawing.Size(227, 26);
            this.вырезатьToolStripMenuItem.Text = "&Вырезать";
            this.вырезатьToolStripMenuItem.Click += new System.EventHandler(this.вырезатьToolStripMenuItem_Click);
            // 
            // копироватьToolStripMenuItem
            // 
            this.копироватьToolStripMenuItem.Name = "копироватьToolStripMenuItem";
            this.копироватьToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.копироватьToolStripMenuItem.Size = new System.Drawing.Size(227, 26);
            this.копироватьToolStripMenuItem.Text = "&Копировать";
            this.копироватьToolStripMenuItem.Click += new System.EventHandler(this.копироватьToolStripMenuItem_Click);
            // 
            // вставитьToolStripMenuItem
            // 
            this.вставитьToolStripMenuItem.Name = "вставитьToolStripMenuItem";
            this.вставитьToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.вставитьToolStripMenuItem.Size = new System.Drawing.Size(227, 26);
            this.вставитьToolStripMenuItem.Text = "Вс&тавить";
            this.вставитьToolStripMenuItem.Click += new System.EventHandler(this.вставитьToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.оПрограммеToolStripMenuItem});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(30, 24);
            this.toolStripMenuItem1.Text = "&?";
            // 
            // оПрограммеToolStripMenuItem
            // 
            this.оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            this.оПрограммеToolStripMenuItem.Size = new System.Drawing.Size(187, 26);
            this.оПрограммеToolStripMenuItem.Text = "&О программе";
            this.оПрограммеToolStripMenuItem.Click += new System.EventHandler(this.оПрограммеToolStripMenuItem_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.numericUpDown1);
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 28);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 42);
            this.panel1.TabIndex = 1;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(172, 6);
            this.numericUpDown1.Margin = new System.Windows.Forms.Padding(4);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(52, 22);
            this.numericUpDown1.TabIndex = 10;
            this.numericUpDown1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.toolTip1.SetToolTip(this.numericUpDown1, "Выбор размера шрифта");
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // comboBox1
            // 
            this.comboBox1.AutoCompleteCustomSource.AddRange(new string[] {
            "Calibri"});
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Calibri",
            "Arial",
            "Times New Roman",
            "Courier New",
            "Courier"});
            this.comboBox1.Location = new System.Drawing.Point(4, 6);
            this.comboBox1.Margin = new System.Windows.Forms.Padding(4);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(160, 24);
            this.comboBox1.TabIndex = 9;
            this.comboBox1.Text = "Шрифт";
            this.toolTip1.SetToolTip(this.comboBox1, "Выбор шрифта");
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // pToolBar
            // 
            this.pToolBar.ContextMenuStrip = this.contextMenuStrip1;
            this.pToolBar.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.pToolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bFileNew,
            this.bFileOpen,
            this.bFileSave,
            this.bFileClose,
            this.bCut,
            this.bCopy,
            this.bPaste,
            this.bHelp,
            this.bAlignmentL,
            this.bLlignmentC,
            this.bAlignmentR,
            this.bBold,
            this.bItalic,
            this.bUnderline,
            this.button1});
            this.pToolBar.Location = new System.Drawing.Point(0, 70);
            this.pToolBar.Name = "pToolBar";
            this.pToolBar.Size = new System.Drawing.Size(800, 27);
            this.pToolBar.TabIndex = 2;
            this.pToolBar.Text = "toolStrip1";
            this.pToolBar.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.pToolBar_ItemClicked);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.вырезатьToolStripMenuItem1,
            this.копироватьToolStripMenuItem1,
            this.вставитьToolStripMenuItem1});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(163, 76);
            // 
            // вырезатьToolStripMenuItem1
            // 
            this.вырезатьToolStripMenuItem1.Name = "вырезатьToolStripMenuItem1";
            this.вырезатьToolStripMenuItem1.Size = new System.Drawing.Size(162, 24);
            this.вырезатьToolStripMenuItem1.Text = "Вырезать";
            // 
            // копироватьToolStripMenuItem1
            // 
            this.копироватьToolStripMenuItem1.Name = "копироватьToolStripMenuItem1";
            this.копироватьToolStripMenuItem1.Size = new System.Drawing.Size(162, 24);
            this.копироватьToolStripMenuItem1.Text = "Копировать";
            // 
            // вставитьToolStripMenuItem1
            // 
            this.вставитьToolStripMenuItem1.Name = "вставитьToolStripMenuItem1";
            this.вставитьToolStripMenuItem1.Size = new System.Drawing.Size(162, 24);
            this.вставитьToolStripMenuItem1.Text = "Вставить";
            // 
            // bFileNew
            // 
            this.bFileNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bFileNew.Image = ((System.Drawing.Image)(resources.GetObject("bFileNew.Image")));
            this.bFileNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bFileNew.Name = "bFileNew";
            this.bFileNew.Size = new System.Drawing.Size(29, 24);
            this.bFileNew.ToolTipText = "Oчистка окна редактирования\r\n";
            this.bFileNew.Visible = false;
            this.bFileNew.Click += new System.EventHandler(this.bFileNew_Click);
            // 
            // bFileOpen
            // 
            this.bFileOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bFileOpen.Image = ((System.Drawing.Image)(resources.GetObject("bFileOpen.Image")));
            this.bFileOpen.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bFileOpen.Name = "bFileOpen";
            this.bFileOpen.Size = new System.Drawing.Size(29, 24);
            this.bFileOpen.ToolTipText = "Открыть файл";
            this.bFileOpen.Click += new System.EventHandler(this.bFileOpen_Click);
            // 
            // bFileSave
            // 
            this.bFileSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bFileSave.Image = ((System.Drawing.Image)(resources.GetObject("bFileSave.Image")));
            this.bFileSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bFileSave.Name = "bFileSave";
            this.bFileSave.Size = new System.Drawing.Size(29, 24);
            this.bFileSave.ToolTipText = "Cохранить как...";
            this.bFileSave.Click += new System.EventHandler(this.bFileSave_Click);
            // 
            // bFileClose
            // 
            this.bFileClose.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bFileClose.Image = ((System.Drawing.Image)(resources.GetObject("bFileClose.Image")));
            this.bFileClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bFileClose.Name = "bFileClose";
            this.bFileClose.Size = new System.Drawing.Size(29, 24);
            this.bFileClose.ToolTipText = "Сохранение и закрытие редактируемого файла";
            this.bFileClose.Click += new System.EventHandler(this.bFileClose_Click);
            // 
            // bCut
            // 
            this.bCut.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bCut.Image = ((System.Drawing.Image)(resources.GetObject("bCut.Image")));
            this.bCut.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bCut.Name = "bCut";
            this.bCut.Size = new System.Drawing.Size(29, 24);
            this.bCut.ToolTipText = "Вырезать";
            this.bCut.Click += new System.EventHandler(this.bCut_Click);
            // 
            // bCopy
            // 
            this.bCopy.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bCopy.Image = ((System.Drawing.Image)(resources.GetObject("bCopy.Image")));
            this.bCopy.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bCopy.Name = "bCopy";
            this.bCopy.Size = new System.Drawing.Size(29, 24);
            this.bCopy.ToolTipText = "Копировать";
            this.bCopy.Click += new System.EventHandler(this.bCopy_Click);
            // 
            // bPaste
            // 
            this.bPaste.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bPaste.Image = ((System.Drawing.Image)(resources.GetObject("bPaste.Image")));
            this.bPaste.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bPaste.Name = "bPaste";
            this.bPaste.Size = new System.Drawing.Size(29, 24);
            this.bPaste.ToolTipText = "Вставить";
            this.bPaste.Click += new System.EventHandler(this.bPaste_Click);
            // 
            // bHelp
            // 
            this.bHelp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bHelp.Image = ((System.Drawing.Image)(resources.GetObject("bHelp.Image")));
            this.bHelp.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bHelp.Name = "bHelp";
            this.bHelp.Size = new System.Drawing.Size(29, 24);
            this.bHelp.ToolTipText = "Справка";
            this.bHelp.Click += new System.EventHandler(this.bHelp_Click);
            // 
            // bAlignmentL
            // 
            this.bAlignmentL.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bAlignmentL.Image = ((System.Drawing.Image)(resources.GetObject("bAlignmentL.Image")));
            this.bAlignmentL.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bAlignmentL.Name = "bAlignmentL";
            this.bAlignmentL.Size = new System.Drawing.Size(29, 24);
            this.bAlignmentL.ToolTipText = "Выравнивание по левому краю";
            this.bAlignmentL.Click += new System.EventHandler(this.bAlignmentL_Click);
            // 
            // bLlignmentC
            // 
            this.bLlignmentC.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bLlignmentC.Image = ((System.Drawing.Image)(resources.GetObject("bLlignmentC.Image")));
            this.bLlignmentC.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bLlignmentC.Name = "bLlignmentC";
            this.bLlignmentC.Size = new System.Drawing.Size(29, 24);
            this.bLlignmentC.ToolTipText = "Выравнивание по центру";
            this.bLlignmentC.Click += new System.EventHandler(this.bLlignmentC_Click);
            // 
            // bAlignmentR
            // 
            this.bAlignmentR.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bAlignmentR.Image = ((System.Drawing.Image)(resources.GetObject("bAlignmentR.Image")));
            this.bAlignmentR.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bAlignmentR.Name = "bAlignmentR";
            this.bAlignmentR.Size = new System.Drawing.Size(29, 24);
            this.bAlignmentR.ToolTipText = "Выравнивание по правому краю";
            this.bAlignmentR.Click += new System.EventHandler(this.bAlignmentR_Click);
            // 
            // bBold
            // 
            this.bBold.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bBold.Image = ((System.Drawing.Image)(resources.GetObject("bBold.Image")));
            this.bBold.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bBold.Name = "bBold";
            this.bBold.Size = new System.Drawing.Size(29, 24);
            this.bBold.Text = "Ж";
            this.bBold.ToolTipText = "Выделение текста полужирным ";
            this.bBold.Click += new System.EventHandler(this.bBold_Click);
            // 
            // bItalic
            // 
            this.bItalic.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bItalic.Image = ((System.Drawing.Image)(resources.GetObject("bItalic.Image")));
            this.bItalic.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bItalic.Name = "bItalic";
            this.bItalic.Size = new System.Drawing.Size(29, 24);
            this.bItalic.Text = "toolStripButton1";
            this.bItalic.ToolTipText = "Выделение текста курсивом\r\n";
            this.bItalic.Click += new System.EventHandler(this.bItalic_Click);
            // 
            // bUnderline
            // 
            this.bUnderline.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bUnderline.Image = ((System.Drawing.Image)(resources.GetObject("bUnderline.Image")));
            this.bUnderline.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.bUnderline.Name = "bUnderline";
            this.bUnderline.Size = new System.Drawing.Size(29, 24);
            this.bUnderline.Text = "toolStripButton1";
            this.bUnderline.ToolTipText = "Нижнее подчеркивание";
            this.bUnderline.Click += new System.EventHandler(this.bUnderline_Click);
            // 
            // button1
            // 
            this.button1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(29, 24);
            this.button1.Text = "toolStripButton1";
            this.button1.ToolTipText = "Список";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // toolTip1
            // 
            this.toolTip1.IsBalloon = true;
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 428);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(800, 22);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(0, 16);
            // 
            // richTextBox1
            // 
            this.richTextBox1.ContextMenuStrip = this.contextMenuStrip1;
            this.richTextBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBox1.Location = new System.Drawing.Point(0, 97);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.richTextBox1.Size = new System.Drawing.Size(800, 331);
            this.richTextBox1.TabIndex = 4;
            this.richTextBox1.Text = "";
            // 
            // openFD
            // 
            this.openFD.FileName = "openFileDialog1";
            this.openFD.Filter = "RTF файлы|*.rtf";
            // 
            // saveFD
            // 
            this.saveFD.Filter = "RTF файлы|*.rtf";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.pToolBar);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.pToolBar.ResumeLayout(false);
            this.pToolBar.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem создатьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem открытьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сохранитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сохранитьКакToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem выходToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem вырезатьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem копироватьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem вставитьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem оПрограммеToolStripMenuItem;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStrip pToolBar;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem вырезатьToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem копироватьToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem вставитьToolStripMenuItem1;
        private System.Windows.Forms.ToolStripButton bFileNew;
        private System.Windows.Forms.ToolStripButton bFileOpen;
        private System.Windows.Forms.ToolStripButton bFileSave;
        private System.Windows.Forms.ToolStripButton bFileClose;
        private System.Windows.Forms.ToolStripButton bCut;
        private System.Windows.Forms.ToolStripButton bCopy;
        private System.Windows.Forms.ToolStripButton bPaste;
        private System.Windows.Forms.ToolStripButton bHelp;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.OpenFileDialog openFD;
        private System.Windows.Forms.SaveFileDialog saveFD;
        private System.Windows.Forms.ToolStripButton bAlignmentL;
        private System.Windows.Forms.ToolStripButton bLlignmentC;
        private System.Windows.Forms.ToolStripButton bAlignmentR;
        private System.Windows.Forms.ToolStripButton bBold;
        private System.Windows.Forms.ToolStripButton bItalic;
        private System.Windows.Forms.ToolStripButton bUnderline;
        private System.Windows.Forms.ToolStripButton button1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
    }
}

