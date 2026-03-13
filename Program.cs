// Challenge 1
bool paidFee = true;
bool emailVerified = false;
bool completedPrerequisite = false;
bool isAdmin = false;

bool canAccessPremiumCourse = (paidFee && emailVerified) || completedPrerequisite || isAdmin;
Console.WriteLine($"Can access premium course: {canAccessPremiumCourse}");

// Challenge 2
bool hasMembership = false;
bool hasID = true;
bool isGuest = true;
bool withMember = true;

bool canEnterGym = (hasMembership && hasID) || (isGuest && withMember);
Console.WriteLine($"Can enter gym: {canEnterGym}");

// Challenge 3
int exp1 = 1;
int exp2 = 3;
int exp3 = 6;
int exp4 = 12;

if (exp1 >= 10)
{
    Console.WriteLine("Bonus level: Goldbonus");
}
else if (exp1 >= 5 && exp1 < 10)
{
    Console.WriteLine("Bonus level: Silver bonus");
}
else if (exp1 >= 2 && exp1 < 5)
{
    Console.WriteLine("Bonus level: Bronze bonus");
}

else 
{
    Console.WriteLine("Bonus level: No bonus");
}

if (exp2 >= 10)
{
    Console.WriteLine("Bonus level: Gold bonus");
}
else if (exp2 >= 5 && exp2 < 10)
{
    Console.WriteLine("Bonus level: Silver bonus");
}
else if (exp2 >= 2 && exp2 < 5)
{
    Console.WriteLine("Bonus level: Bronze bonus");
}
else
{
    Console.WriteLine("Bonus level: No bonus");
}

if (exp3 >= 10)
{
    Console.WriteLine("Bonus level: Gold bonus");
}
else if (exp3 >= 5 && exp3 < 10)
{
    Console.WriteLine("Bonus level: Silver bonus");
}
else if (exp3 >= 2 && exp3 < 5)
{
    Console.WriteLine("Bonus level: Bronze bonus");
}
else
{
    Console.WriteLine("Bonus level: No bonus");
}

if (exp4 >= 10)
{
    Console.WriteLine("Bonus level: Gold bonus");
}
else if (exp4 >= 5 && exp4 < 10)
{
    Console.WriteLine("Bonus level: Silver bonus");
}
else if (exp4 >= 2 && exp4 < 5)
{
    Console.WriteLine("Bonus level: Bronze bonus");
}
else
{
    Console.WriteLine("Bonus level: No bonus");
}

// Challenge 4
bool hasLicense = true;
bool ageAbove21 = false;
bool isVIP = true;
hasID = true;

bool canRentCar = (hasLicense && ageAbove21) || (isVIP && hasID);
Console.WriteLine($"Can rent car: {canRentCar}");

// Challenge 5
bool correctPassword = true;
bool phoneVerified = true;
emailVerified = false;
isAdmin = false;
bool accountActive = true;

bool canFullyAccessSystem = (correctPassword && phoneVerified && emailVerified) || (isAdmin && emailVerified);
Console.WriteLine($"Can access system: {canFullyAccessSystem}");