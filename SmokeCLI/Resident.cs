using System;
using System.Collections.Generic;
using System.Text;

namespace SmokeCLI
{
    internal class Resident
    {

        public int ResidentID { get; set; }
        public int Age { get; set; }
        public int? AmtWeekdays { get; set; }
        public int? AmtWeekends { get; set; }
        public Ethnicity Ethnicity { get; set; }
        public string Gender { get; set; }
        public string GrossIncome { get; set; }
        public string MaritalStatus { get; set; }
        public Nationality Nationality { get; set; }
        public string Qualification {  get; set; }
        public string Region { get; set; }
        public string Smoke {  get; set; }
        public string Type { get; set; }

        public string Average
        {

            get
            {
                if (AmtWeekdays is null || AmtWeekends is null) return "NaN";
                return $"{(AmtWeekdays * 5 + AmtWeekends * 2) / 7.0:0.00}";

            }
        }


        public override string  ToString()=>
            $"\tResident ID: {ResidentID}\n" +
            $"\tAge: {Age}\n" +
            $"\tAmtWeekdays: {(AmtWeekdays is null ? "NA" : AmtWeekdays)}\n" +
            $"\tAmtWeekends: {(AmtWeekends is null ? "NA" : AmtWeekends)}\n" +
            $"\tEthnicity: {Ethnicity.EthnicityName}\n" +
            $"\tGender: {Gender}\n" +
            $"\tGross Income: {GrossIncome}\n" +
            $"\tMarital Status: {MaritalStatus}\n" +
            $"\tNationality: {Nationality.NationalityName}\n" +
            $"\tQualification: {Qualification}\n" +
            $"\tRegion: {Region}\n" +
            $"\tSmoke: {Smoke}\n" +
            $"\tType: {Type}\n" +
            $"\tAverage: {Average}\n";

        public Resident(int id, string row)
        {
            var tmp = row.Split(';');
            ResidentID = id;
            Age = int.Parse(tmp[0]);
            AmtWeekdays = int.TryParse(tmp[1],out int weekdays ) ? weekdays : null;
            AmtWeekends = int.TryParse(tmp[2],out int weekends ) ? weekends : null;
            Ethnicity = new()
            {
                EthnicityID = int.Parse(tmp[3]),
                EthnicityName = tmp[4],
            };
            Gender = tmp[5];
            GrossIncome = tmp[6];
            MaritalStatus = tmp[7];
            Nationality = new()
            {
                NationalityID = int.Parse(tmp[8]),
                NationalityName = tmp[9],
            };
            Qualification = tmp[10];
            Region = tmp[11];
            Smoke = tmp[12];
            Type = tmp[13];

        }

    }
}
