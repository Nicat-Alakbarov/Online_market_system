using System.Text.RegularExpressions;

namespace Market_sistemi
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, (decimal price, string unit)> productList;
        private readonly Dictionary<string, int> c;
        private string currentProduct = null;
        private int totalCount = 0;

        public Form1()
        {
            InitializeComponent();

            productList = new Dictionary<string, (decimal price, string unit)>
            {
            { "Zavod çörəyi",    (0.65m,  "ədəd") },
            { "Pəhriz çörəyi",   (2m,     "ədəd") },
            { "Un",              (1m,     "ədəd") },
            { "Makaron",         (1.50m,  "ədəd") },
            { "Şor qoğal",       (0.60m,  "ədəd") },
            { "Şirin qoğal",     (0.60m,  "ədəd") },
            { "Kətə",            (0.60m,  "ədəd") },
            { "Bulka",           (0.60m,  "ədəd") },
            { "Qozlu paxlava",   (0.70m,  "ədəd") },
            { "Türk paxlavası",  (0.70m,  "ədəd") },
            { "Ballı tort",      (20m,    "ədəd") },
            { "Meyvəli tort",    (18m,    "ədəd") },
            { "Alma",            (1.50m,  "kq")   },
            { "Çiyələk",         (1m,     "ədəd") },
            { "Ərik",            (2m,     "kq")   },
            { "Şaftalı",         (2.20m,  "kq")   },
            { "Üzüm",            (1m,     "kq")   },
            { "Gavalı",          (1.20m,  "kq")   },
            { "Moruq",           (2m,     "ədəd") },
            { "Limon",           (2m,     "kq")   },
            { "Kişniş",          (0.10m,  "dəstə") },
            { "Şüyüd",           (0.10m,  "dəstə") },
            { "Cəfəri",          (0.10m,  "dəstə") },
            { "Kəvər",           (0.10m,  "dəstə") },
            { "Quzu",            (19m,    "kq")   },
            { "Mal",             (15m,    "kq")   },
            { "Toyuq",           (6m,     "kq")   },
            { "Balıq",           (10m,    "kq")   },
            { "Yumurta",         (1.50m,  "ədəd") },
            { "Süd",             (2m,     "litr")  },
            { "Kərə yağı",       (18m,    "kq")   },
            { "Qatıq",           (2m,     "ədəd") },
            { "Pendir",          (7m,     "ədəd") },
            { "Şor",             (2.50m,  "ədəd") },
            { "Bal",             (7m,     "ədəd") },
            { "Kolbasa",         (14m,    "kq")   },
            { "Qazlı su",        (0.80m,  "ədəd") },
            { "Qazsız su",       (0.70m,  "ədəd") },
            { "Albalı kompotu",  (2m,     "ədəd") },
            { "Feyxoa kompotu",  (2m,     "ədəd") },
            { "Ananas şirəsi",   (1.80m,  "ədəd") },
            { "Alma şirəsi",     (1.80m,  "ədəd") },
            { "Qarabaşaq",       (2.20m,  "ədəd") },
            { "Düyü",            (4m,     "ədəd") },
            { "Mərci",           (3m,     "ədəd") },
            { "Bulqur",          (2.20m,  "ədəd") },
            { "Xörək duzu",      (0.50m,  "ədəd") },
            { "Çay",             (20m,    "ədəd") },
            };

            c = new Dictionary<string, int>();
            foreach (var key in productList.Keys)
                c[key] = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            logo.Visible = true;
            logo.Location = new Point(465, 95);
            flour_menu.Visible = false;
            fruit_menu.Visible = false;
            animal_menu.Visible = false;
            drink_menu.Visible = false;
            panel_basket.Visible = false;
            panel_1.Visible = false;
            panel_2.Visible = false;
            panel_3.Visible = false;
            panel_4.Visible = false;
            panelDetails.Visible = false;
            timer1.Start();
        }

        private void exit_Click(object sender, EventArgs e)
        {
            DialogResult d = MessageBox.Show("Çıxmaq istədiyinizdən əminsiniz?", "Çıxış",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.Yes) Close();
        }

        private void ShowOnlyPanel(Panel target)
        {
            logo.Visible = false;
            ad.Visible = false;
            panel_1.Visible = false;
            panel_2.Visible = false;
            panel_3.Visible = false;
            panel_4.Visible = false;
            target.Visible = true;
        }

        private void flour_menu_Click(object sender, EventArgs e) => ShowOnlyPanel(panel_1);
        private void fruit_menu_Click(object sender, EventArgs e) => ShowOnlyPanel(panel_2);
        private void animal_menu_Click(object sender, EventArgs e) => ShowOnlyPanel(panel_3);
        private void drink_menu_Click(object sender, EventArgs e) => ShowOnlyPanel(panel_4);

        int timerTick = 0;
        string lastInformText = "";

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(inform.Text)) return;

            if (lastInformText != inform.Text)
            {
                timerTick = 0;
                lastInformText = inform.Text;
            }
            else
            {
                timerTick++;
                if (timerTick == 5)
                {
                    inform.Text = "";
                    timerTick = 0;
                }
            }
        }

        private void OpenProductDetails(string productKey, Image img, string displayName,
                                        string priceText, string description, Panel sourcePanel)
        {
            currentProduct = productKey;
            productImg.Image = img;
            productName.Text = displayName;
            productPrice.Text = priceText;
            productText.Text = description;
            panelDetails.BackColor = sourcePanel.BackColor;

            panel_1.Enabled = false;
            panel_2.Enabled = false;
            panel_3.Enabled = false;
            panel_4.Enabled = false;
            panel1.Enabled = false;
            flour_menu.Enabled = false;
            fruit_menu.Enabled = false;
            animal_menu.Enabled = false;
            drink_menu.Enabled = false;

            panelDetails.Visible = true;
        }

        private void bread1_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Zavod çörəyi", pictureBox3.Image, "Zavod çörəyi",
                "0.65 AZN", "NUR brendinin 600 q zavod çörəyi məhsulu.", panel_1);

        private void bread2_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Pəhriz çörəyi", pictureBox5.Image, "Pəhriz çörəyi",
                "2 AZN", "İVANOVKA brendinin 400 q Pəhriz çörəyi məhsulu.", panel_1);

        private void flour_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Un", pictureBox6.Image, "Əla növ un",
                "1 AZN", "BISMAK brendinin 1 kq Əla növ un məhsulu.", panel_1);

        private void pasta_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Makaron", pictureBox14.Image, "Makaron (qələm)",
                "1.50 AZN", "ANKARA brendinin 500 q Makaron (qələm) məhsulu.", panel_1);

        private void qoghal_1_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Şor qoğal", pictureBox10.Image, "Şor qoğal",
                "0.60 AZN", "Marketimizin Şor qoğal məhsulu.", panel_1);

        private void qoghal_2_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Şirin qoğal", pictureBox12.Image, "Şirin qoğal",
                "0.60 AZN", "Marketimizin Şirin qoğal məhsulu.", panel_1);

        private void kata_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Kətə", pictureBox8.Image, "Kətə",
                "0.60 AZN", "Marketimizin Kətə məhsulu.", panel_1);

        private void bulka_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Bulka", pictureBox4.Image, "Bulka",
                "0.60 AZN", "Marketimizin Bulka məhsulu.", panel_1);

        private void paxlava_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Qozlu paxlava", pictureBox7.Image, "Qozlu paxlava",
                "0.70 AZN", "Marketimizin Qozlu paxlava məhsulu.", panel_1);

        private void turk_paxlava_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Türk paxlavası", pictureBox11.Image, "Türk paxlavası",
                "0.70 AZN", "Marketimizin Türk paxlavası məhsulu.", panel_1);

        private void balli_tort_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Ballı tort", pictureBox9.Image, "Ballı tort",
                "20 AZN", "Marketimizin Ballı tort məhsulu.", panel_1);

        private void meyveli_tort_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Meyvəli tort", pictureBox13.Image, "Meyvəli tort",
                "18 AZN", "Marketimizin Meyvəli tort məhsulu.", panel_1);

        private void apple_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Alma", pictureBox18.Image, "Alma",
                "1.50 AZN", "Marketimizin yerli qırmızı Alma məhsulu.", panel_2);

        private void strawberry_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Çiyələk", pictureBox26.Image, "Çiyələk (paket)",
                "1 AZN", "Marketimizin yerli Çiyələk (paket) məhsulu - 500 q.", panel_2);

        private void apricot_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Ərik", pictureBox25.Image, "Ərik",
                "2 AZN", "Marketimizin yerli Ərik məhsulu.", panel_2);

        private void peach_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Şaftalı", pictureBox21.Image, "Şaftalı",
                "2.20 AZN", "Marketimizin yerli Şaftalı məhsulu.", panel_2);

        private void grape_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Üzüm", pictureBox24.Image, "Üzüm",
                "1 AZN", "Marketimizin yerli qırmızı Üzüm məhsulu.", panel_2);

        private void grop_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Gavalı", pictureBox15.Image, "Gavalı",
                "1.20 AZN", "Marketimizin yerli Gavalı məhsulu.", panel_2);

        private void raspberry_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Moruq", pictureBox23.Image, "Moruq (paket)",
                "2 AZN", "Marketimizin yerli Moruq (paket) məhsulu - 300 q.", panel_2);

        private void lemon_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Limon", pictureBox16.Image, "Limon",
                "2 AZN", "Marketimizin yerli Limon məhsulu.", panel_2);

        private void kisnis_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Kişniş", pictureBox22.Image, "Kişniş",
                "0.10 AZN", "Marketimizin yerli Kişniş məhsulu.", panel_2);

        private void suyud_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Şüyüd", pictureBox17.Image, "Şüyüd",
                "0.10 AZN", "Marketimizin yerli Şüyüd məhsulu.", panel_2);

        private void cafari_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Cəfəri", pictureBox19.Image, "Cəfəri",
                "0.10 AZN", "Marketimizin yerli Cəfəri məhsulu.", panel_2);

        private void kavar_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Kəvər", pictureBox20.Image, "Kəvər",
                "0.10 AZN", "Marketimizin yerli Kəvər məhsulu.", panel_2);

        private void sheep_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Quzu", pictureBox30.Image, "Quzu əti",
                "19 AZN", "HALAL ƏT brendinin Quzu əti məhsulu.", panel_3);

        private void cow_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Mal", pictureBox38.Image, "Mal əti",
                "15 AZN", "HALAL ƏT brendinin Mal əti məhsulu.", panel_3);

        private void chicken_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Toyuq", pictureBox37.Image, "Toyuq əti",
                "6 AZN", "PIRSAAT brendinin Toyuq əti məhsulu.", panel_3);

        private void fish_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Balıq", pictureBox33.Image, "Balıq əti",
                "10 AZN", "XƏZƏR brendinin Balıq əti məhsulu.", panel_3);

        private void egg_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Yumurta", pictureBox36.Image, "Yumurta (10 ədəd)",
                "1.50 AZN", "PIRSAAT brendinin sarı Yumurta 10-lu məhsulu.", panel_3);

        private void milk_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Süd", pictureBox27.Image, "Süd",
                "2 AZN", "AZƏRSÜD brendinin 1 l Süd 3.2% məhsulu.", panel_3);

        private void butter_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Kərə yağı", pictureBox35.Image, "Kərə yağı",
                "18 AZN", "WESTGOLD brendinin 1 kq Kərə yağı məhsulu.", panel_3);

        private void qatıq_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Qatıq", pictureBox28.Image, "Qatıq",
                "2 AZN", "AZƏRSÜD brendinin 1 l Kənd Qatığı 3.2% məhsulu.", panel_3);

        private void pendir_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Pendir", pictureBox34.Image, "Pendir",
                "7 AZN", "ATENA brendinin 1 kq Bəyaz Pendir məhsulu.", panel_3);

        private void şor_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Şor", pictureBox29.Image, "Şor",
                "2.50 AZN", "N1 brendinin 400 q Qaymaqlı Şor məhsulu.", panel_3);

        private void bal_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Bal", pictureBox31.Image, "Bal",
                "7 AZN", "SAF BAL brendinin 1 kq Təbii Çiçək Balı məhsulu.", panel_3);

        private void kolbasa_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Kolbasa", pictureBox32.Image, "Kolbasa",
                "14 AZN", "SAB brendinin 1 kq Bişmiş Kolbasa məhsulu.", panel_3);

        private void water_1_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Qazlı su", pictureBox42.Image, "Qazlı su",
                "0.80 AZN", "SİRAB brendinin 1 l Qazlı su məhsulu.", panel_4);

        private void water_2_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Qazsız su", pictureBox50.Image, "Qazsız su",
                "0.70 AZN", "SİRAB brendinin 1 l Qazsız su məhsulu.", panel_4);

        private void kompot_1_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Albalı kompotu", pictureBox49.Image, "Albalı kompotu",
                "2 AZN", "BİZİM TARLA brendinin 1 l Albalı kompotu məhsulu.", panel_4);

        private void kompot_2_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Feyxoa kompotu", pictureBox45.Image, "Feyxoa kompotu",
                "2 AZN", "BİZİM TARLA brendinin 1 l Feyxoa kompotu məhsulu.", panel_4);

        private void meyve_1_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Ananas şirəsi", pictureBox48.Image, "Ananas şirəsi",
                "1.80 AZN", "NATURA brendinin 1 l Ananas şirəsi məhsulu.", panel_4);

        private void meyve_2_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Alma şirəsi", pictureBox39.Image, "Alma şirəsi",
                "1.80 AZN", "NATURA brendinin 1 l Alma şirəsi məhsulu.", panel_4);

        private void qarabaşaq_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Qarabaşaq", pictureBox47.Image, "Qarabaşaq (paket)",
                "2.20 AZN", "RICHMOND brendinin 800 q Qarabaşaq məhsulu.", panel_4);

        private void düyü_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Düyü", pictureBox40.Image, "Düyü (banka)",
                "4 AZN", "SULTAN brendinin 1 kq Basmati Düyü məhsulu.", panel_4);

        private void mərci_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Mərci", pictureBox46.Image, "Mərci (paket)",
                "3 AZN", "RICHMOND brendinin 800 q qırmızı Mərci məhsulu.", panel_4);

        private void bulqur_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Bulqur", pictureBox41.Image, "Bulqur (paket)",
                "2.20 AZN", "ANKARA brendinin 800 q Bulqur məhsulu.", panel_4);

        private void duz_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Xörək duzu", pictureBox43.Image, "Duz (paket)",
                "0.50 AZN", "AZƏRDUZ brendinin 1 kq Xörək Duzu məhsulu.", panel_4);

        private void çay_Click(object sender, MouseEventArgs e) =>
            OpenProductDetails("Çay", pictureBox44.Image, "Çay",
                "20 AZN", "AZERÇAY brendinin 1 kq Çay buketi məhsulu.", panel_4);

        private void confirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(productCount.Text))
            {
                MessageBox.Show("Zəhmət olmasa, məhsul sayını daxil edin!", "Xəbərdarlıq!",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(productCount.Text.Trim(), out int qty) || qty <= 0)
            {
                MessageBox.Show("Məhsul sayı düzgün və sıfırdan böyük olmalıdır!", "Xəbərdarlıq!",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (currentProduct == null || !productList.ContainsKey(currentProduct))
            {
                MessageBox.Show("Məhsul seçilməyib!", "Xəbərdarlıq!",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddToBasket(currentProduct, qty);
            currentProduct = null;
            CloseProductDetails();
        }

        private void AddToBasket(string key, int qty)
        {
            var (price, unit) = productList[key];
            c[key] += qty;
            totalCount += qty;
            label1.Text = totalCount.ToString();

            string displayName = productName.Text;
            string listEntry = $"{c[key]} {unit} {displayName} - {price * c[key]} AZN";

            bool found = false;
            for (int i = 0; i < list.Items.Count; i++)
            {
                if (list.Items[i].ToString()!.Contains(key))
                {
                    list.Items[i] = listEntry;
                    found = true;
                    break;
                }
            }
            if (!found) list.Items.Add(listEntry);

            inform.Text = $"{qty} {unit} {displayName.ToLower()} səbətə əlavə olundu.";
            calculateTotal();
        }

        private void CloseProductDetails()
        {
            panelDetails.Visible = false;
            productCount.Text = "";
            panel_1.Enabled = true;
            panel_2.Enabled = true;
            panel_3.Enabled = true;
            panel_4.Enabled = true;
            panel1.Enabled = true;
            flour_menu.Enabled = true;
            fruit_menu.Enabled = true;
            animal_menu.Enabled = true;
            drink_menu.Enabled = true;
        }

        private void exit2_Click(object sender, EventArgs e)
        {
            currentProduct = null;
            CloseProductDetails();
        }

        private void calculateTotal()
        {
            decimal total = 0;
            foreach (var key in productList.Keys)
                total += productList[key].price * c[key];

            label_total.Text = total.ToString("0.##") + " AZN";
        }

        bool shouldShowLogo = true;

        private void products_Click(object sender, EventArgs e)
        {
            if (shouldShowLogo)
            {
                logo.Top = 143;
                ad.Top = 687;
                logo.Visible = true;
                ad.Visible = true;
            }
            panel_basket.Visible = false;
            flour_menu.Visible = true;
            fruit_menu.Visible = true;
            animal_menu.Visible = true;
            drink_menu.Visible = true;
            shouldShowLogo = false;
        }

        private void basket_Click(object sender, EventArgs e)
        {
            logo.Visible = false;
            ad.Visible = false;
            shouldShowLogo = true;
            flour_menu.Visible = false;
            fruit_menu.Visible = false;
            animal_menu.Visible = false;
            drink_menu.Visible = false;
            panel_1.Visible = false;
            panel_2.Visible = false;
            panel_3.Visible = false;
            panel_4.Visible = false;
            panelDetails.Visible = false;
            panel_basket.Visible = true;

            bool isEmpty = totalCount == 0;
            panel_basket.Enabled = !isEmpty;
            label_empty.Visible = isEmpty;

            calculateTotal();
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (list.SelectedItem == null)
            {
                MessageBox.Show("Silmək istədiyiniz məhsulu seçin!", "Xəbərdarlıq!",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult d = MessageBox.Show("Seçdiyiniz məhsulu səbətdən silmək istədiyinizə əminsiniz?",
                "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.No) return;

            string selected = list.SelectedItem.ToString()!;
            foreach (string key in productList.Keys)
            {
                if (selected.Contains(key))
                {
                    totalCount -= c[key];
                    label1.Text = totalCount.ToString();
                    label_empty.Visible = totalCount == 0;
                    c[key] = 0;
                    list.Items.Remove(list.SelectedItem);
                    calculateTotal();
                    MessageBox.Show("Seçdiyiniz məhsul səbətdən silindi!", "Məlumat",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
        }

        private void clear_Click(object sender, EventArgs e)
        {
            if (list.Items.Count == 0)
            {
                MessageBox.Show("Səbət artıq təmizdir!", "Xəbərdarlıq!",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                label_empty.Visible = true;
                return;
            }

            DialogResult d = MessageBox.Show("Səbəti təmizləmək istədiyinizə əminsiniz?",
                "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d == DialogResult.No) return;

            list.Items.Clear();
            totalCount = 0;
            label1.Text = "0";
            foreach (string key in productList.Keys) c[key] = 0;
            calculateTotal();
            label_empty.Visible = true;
            MessageBox.Show("Səbət təmizləndi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void order_Click(object sender, EventArgs e)
        {
            if (totalCount == 0)
            {
                MessageBox.Show("Səbətiniz boşdur!", "Xəbərdarlıq",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            delete.Enabled = false;
            clear.Enabled = false;
            order.Enabled = false;
            radioText.Visible = true;
            radioButton1.Enabled = true;
            radioButton2.Enabled = true;
            radioButton1.Checked = true;
            radioButton1.Visible = true;
            radioButton2.Visible = true;
            next1.Visible = true;
            next1.Enabled = true;
            back1.Visible = true;
        }

        private void next1_Click(object sender, EventArgs e)
        {
            label_ad.Visible = true;
            textBox_ad.Visible = true;
            label_tel.Visible = true;
            comboBox1.Visible = true;
            textBox_tel.Visible = true;
            next2.Visible = true;
            back2.Visible = true;
            next1.Enabled = false;
            radioButton1.Enabled = false;
            radioButton2.Enabled = false;
        }

        private void back1_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            delete.Enabled = true;
            clear.Enabled = true;
            order.Enabled = true;
            textBox_ad.Enabled = true;
            comboBox1.Enabled = true;
            textBox_tel.Enabled = true;
            radioText.Visible = false;
            radioButton1.Checked = false;
            radioButton1.Visible = false;
            radioButton2.Visible = false;
            label_ad.Visible = false;
            textBox_ad.Visible = false;
            label_tel.Visible = false;
            comboBox1.Visible = false;
            textBox_tel.Visible = false;
            next2.Visible = false;
            back2.Visible = false;
            label_kod.Visible = false;
            textBox_kod.Visible = false;
            next3.Visible = false;
            back3.Visible = false;
            next1.Visible = false;
            back1.Visible = false;
            payment.Visible = false;
            textBox_kod.Enabled = true;
            next3.Enabled = true;
        }

        private void next2_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            int spaceCount = textBox_ad.Text.Trim().Count(ch => ch == ' ');
            if (textBox_ad.Text.Length < 7 || spaceCount != 1
                || !textBox_ad.Text.Any(ch => char.IsLetter(ch))
                || textBox_ad.Text.Any(ch => char.IsDigit(ch)))
            {
                errorProvider1.SetError(textBox_ad, "Daxil etdiyiniz ad və soyad düzgün deyil!");
                return;
            }
            if (textBox_tel.Text.Length != 7
                || textBox_tel.Text.Any(ch => char.IsLetter(ch) || ch == ' '))
            {
                errorProvider1.SetError(textBox_tel, "Daxil etdiyiniz telefon nömrəsi düzgün deyil!");
                return;
            }
            errorProvider1.Clear();
            next2.Visible = false;
            back2.Visible = false;
            label_kod.Visible = true;
            textBox_ad.Enabled = false;
            comboBox1.Enabled = false;
            textBox_tel.Enabled = false;
            textBox_kod.Text = "";
            textBox_kod.Visible = true;
            next3.Visible = true;
            back3.Visible = true;
        }

        private void back2_Click(object sender, EventArgs e)
        {
            label_ad.Visible = false;
            textBox_ad.Visible = false;
            label_tel.Visible = false;
            comboBox1.Visible = false;
            textBox_tel.Visible = false;
            next2.Visible = false;
            back2.Visible = false;
            radioButton1.Enabled = true;
            radioButton2.Enabled = true;
            next1.Enabled = true;
            payment.Visible = false;
            textBox_kod.Enabled = true;
        }

        private void next3_Click(object sender, EventArgs e)
        {
            if (textBox_kod.Text == "123456")
            {
                next3.Enabled = false;
                textBox_kod.Enabled = false;
                payment.Visible = true;
            }
            else
            {
                MessageBox.Show("Daxil etdiyiniz kod düzgün deyil!", "Xəbərdarlıq!",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void back3_Click(object sender, EventArgs e)
        {
            next2.Visible = true;
            next2.Enabled = true;
            back2.Visible = true;
            label_kod.Visible = false;
            textBox_kod.Visible = false;
            textBox_kod.Enabled = true;
            next3.Visible = false;
            back3.Visible = false;
            textBox_ad.Enabled = true;
            comboBox1.Enabled = true;
            textBox_tel.Enabled = true;
            payment.Visible = false;
            next3.Enabled = true;
        }

        private void payment_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            card_number.Text = "";
            expiration.Text = "";
            cvc.Text = "";
            amount.Text = label_total.Text;
            panel1.Enabled = false;
            panel_basket.Enabled = false;
            panel_payment.Visible = true;
        }

        private readonly HashSet<string> validCodes = new HashSet<string> { "010", "050", "051", "055", "099", "070", "077", "060" };
        string lastSelectedItem = "010";

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
            => lastSelectedItem = comboBox1.Text;

        private void comboBox1_Leave(object sender, EventArgs e)
        {
            if (!validCodes.Contains(comboBox1.Text))
                comboBox1.Text = lastSelectedItem;
        }

        private void textBox_ad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == ' ' && !textBox_ad.Text.Contains(' '))
                e.Handled = false;
            else if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void textBox_tel_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) ||
                (textBox_tel.Text.Length >= 7 && !char.IsControl(e.KeyChar)))
                e.Handled = true;
        }

        private void textBox_kod_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) ||
                (textBox_kod.Text.Length >= 6 && !char.IsControl(e.KeyChar)))
                e.Handled = true;
        }

        private void complete_payment_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            int spaceCount = card_number.Text.Count(ch => ch == ' ');
            if (card_number.Text.Length != 19 || spaceCount != 3)
            {
                errorProvider1.SetError(card_number, "Daxil etdiyiniz kart nömrəsi düzgün deyil!");
                return;
            }
            if (!Regex.IsMatch(expiration.Text, @"^(0[1-9]|1[0-2])[/.\-](2[6-9]|[3-9][0-9])$"))
            {
                errorProvider1.SetError(expiration, "Son istifadə tarixi düzgün deyil! (MM/YY)");
                return;
            }
            if (cvc.Text.Length != 3 || cvc.Text.Any(ch => ch == ' '))
            {
                errorProvider1.SetError(cvc, "CVC kodu 3 rəqəmdən ibarət olmalıdır!");
                return;
            }
            errorProvider1.Clear();

            DialogResult d = MessageBox.Show("Ödənişi təsdiqləyirsiniz?", "Təsdiqləmə",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (d != DialogResult.Yes) return;

            string lastFour = card_number.Text.Substring(card_number.Text.Length - 4, 4);

            close_Click(sender, e);
            back1_Click(sender, e);

            list.Items.Clear();
            totalCount = 0;
            label1.Text = "0";
            foreach (string key in productList.Keys) c[key] = 0;
            calculateTotal();
            label_empty.Visible = true;

            MessageBox.Show(
                $"Ödəmə uğurla tamamlandı! Sifarişiniz qəbul edildi.\n" +
                $"Ödənişin detalları:\n" +
                $"Kart nömrəsi: **** **** **** {lastFour}\n" +
                $"Kartdan çıxılan məbləğ: {amount.Text}\n" +
                $"Bizi seçdiyiniz üçün təşəkkür edirik!",
                "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void close_Click(object sender, EventArgs e)
        {
            panel_payment.Visible = false;
            panel1.Enabled = true;
            panel_basket.Enabled = true;
        }
    }
}