using System;

namespace ClassTask;

public class Doctor
{
    string _fullName = "";
    string _speciality = "";
    int _experience;

    public Doctor(){}

    public Doctor(string fullname, string speciality)
    {
        _fullName = fullname;
        _speciality = speciality;
    }

    public Doctor(string fullname, string speciality, int experience)
    {
        _fullName = fullname;
        _speciality  = speciality;
        _experience = experience;
    }

    public string TreatPatient(string patientName)
    {
        return $"{_fullName} is treating a patient named {patientName}.";
    }

    public string PerformMedicalExamination(string patientName)
    {
        return $"{_fullName} is performing a medical examination on {patientName}.";
    }

    public string PrescribeMedication(string patientName, string medication)
    {
        return  $"{_fullName} prescribes {medication} for {patientName}.";
    }

    public void SetExperience(int years)
    {
        _experience = years;
    }

    public int GetExperience()
    {
        return _experience;
    }

    public string GetFullName()
    {
        return _fullName;
    }

    public string GetSpeciality()
    {
        return _speciality;
    }
}
