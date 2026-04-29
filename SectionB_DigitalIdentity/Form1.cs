namespace Section_B_Question_2
{
    public partial class Form1 : Form
    {

        string FullName;
        string IDNumber;
        int Age;
        string CitizenshipStatus;

        public Form1()
        {
            InitializeComponent();
        }

        void UpdateInputs()
        {
            FullName = txtName.Text;
            IDNumber = txtID.Text;
            CitizenshipStatus = cmbCitizen.Text;
        }

        private void btnValidateID_Click(object sender, EventArgs e)
        {
            CitizenProfile citizenprofile = new CitizenProfile(txtName.Text, txtID.Text, cmbCitizen.Text);

            lblIDOutput.Text = citizenprofile.ValidateID();
        }

        private void btnGenProfile_Click(object sender, EventArgs e)
        {
            CitizenProfile citizenprofile = new CitizenProfile(txtName.Text, txtID.Text, cmbCitizen.Text);

            string output = $"==== DIGITAL CITIZEN SUMMARY ====\n" +
                $"Name: {citizenprofile.Name}\r\n" +
                $"ID Number: {citizenprofile.IDNumber}\r\n" +
                $"Age: {citizenprofile.CalculateAge()}\r\n" +
                $"Citizenship: {citizenprofile.Citizenship}\r\n" +
                $"Validation: {citizenprofile.ValidateID()}\r\n" +
                $"Processed at: Home Affairs Digital Desk\r\n" +
                $"Timestamp: {DateTime.Now}";

            txtProfile.Text = output;
        }

        //public int CalculateAge()
        //{
        //    UpdateInputs();

        //    DateTime currentDate = DateTime.Now;

        //    string idYear = IDNumber.Substring(0, 2);
        //    int yearTwoDigits = int.Parse(idYear);

        //    int currentYearTwoDigits = DateTime.Now.Year % 100;
        //    string century = (yearTwoDigits <= currentYearTwoDigits) ? "20" : "19";

        //    int fullYear = int.Parse(century + idYear);

        //    int currentYear = DateTime.Now.Year;

        //    int age = currentYear - fullYear;

        //    return age;
        //}

        //public string ValidateID()
        //{
        //    UpdateInputs();

        //    bool isValid = false;

        //    IDNumber = IDNumber.Trim();

        //    if (IDNumber.Length != 13)
        //    {
        //        return "ID Number Must Be 13 Digits";
        //    }

        //    if (!IDNumber.All(char.IsDigit))
        //    {
        //        return "ID Number Must Only Be Numbers";
        //    }

        //    int age = CalculateAge();

        //    if (age < 0 || age > 140)
        //    {
        //        return "ID Age Is Invalid";
        //    }

        //    return $"ID Valid. Citizen is {CalculateAge()} years old.";
        //}

        ////public bool ValidateID()
        ////{
        ////    UpdateInputs();

        ////    bool isValid = false;

        ////    IDNumber = IDNumber.Trim();

        ////    if (IDNumber.Length == 13 &&
        ////        IDNumber.All(char.IsDigit) &&
        ////        CalculateAge() >= 0 &&
        ////        CalculateAge() <= 140)
        ////    {
        ////        isValid = true;
        ////    }
        ////    else
        ////    {
        ////        isValid = false;
        ////    }

        ////    return isValid;
        ////}
    }
}
