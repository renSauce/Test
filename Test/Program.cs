int Control(int altitude)
{
    int thruster;

    if (altitude > 100)
    {
        thruster = 0; // thruster off
    }
    else if (altitude > 0)
    {
        thruster = 1; // thruster on
    }
    else
    {
        thruster = 0; // thruster off
    }

    return thruster;
}


void Test(int altitude)
{
    int thruster = Control(altitude);
    bool behaviorCorrect = (altitude > 100 && thruster == 0) ||
                           (altitude <= 100 && altitude > 0 && thruster == 1) ||
                           (altitude <= 0 && thruster == 0);
    var behaviorCorrectIcon = behaviorCorrect ? "✅" : "❌";
    Console.WriteLine($"For altitude {altitude}, your thruster is {thruster} |{behaviorCorrectIcon}|");
}

Test(150);
Test(100);
Test(50);
Test(0);
Test(-1);
