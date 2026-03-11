//Challenge 1
bool paidFees = true;
bool hasIDcard = true;
bool hasDoneMatric = false;
bool isCitizen = false;

bool canTakeExam = (paidFees && hasIDcard) || hasDoneMatric || isCitizen;
Console.WriteLine($"Can take exam: {canTakeExam}");

//Challenge 2
bool hasDoneRegistration = true;
paidFees = false;
hasIDcard = true;
isCitizen = false;

bool canAccessSchoolPortal = (hasDoneRegistration && paidFees) || (isCitizen && hasIDcard);
Console.WriteLine($"Can access school portal: {canAccessSchoolPortal}");

//Challenge 3
int score1 = 45;
int score2 = 55;
int score3 = 65;
int score4 = 85;
//Score 1
if (score1 >= 80)
{
    Console.WriteLine($"Score: {score1}, Grade: A");
}
else if (score1 >= 60)
{
    Console.WriteLine($"Score: {score1}, Grade: B");
}
else if (score1 >= 50)
{
    Console.WriteLine($"Score: {score1}, Grade: C");
}
else
{
    Console.WriteLine($"Score: {score1}, Grade: Fail");
}
//Score 2
if (score2 >= 80)
{
    Console.WriteLine($"Score: {score2}, Grade: A");
}
else if (score2 >= 60)
{
    Console.WriteLine($"Score: {score2}, Grade: B");
}
else if (score2 >= 50)
{
    Console.WriteLine($"Score: {score2}, Grade: C");
}
else
{
    Console.WriteLine($"Score: {score2}, Grade: Fail");
}
//Score 3
if (score3 >= 80)
{
    Console.WriteLine($"Score: {score3}, Grade: A");
}
else if (score3 >= 60)
{
    Console.WriteLine($"Score: {score3}, Grade: B");
}
else if (score3 >= 50)
{
    Console.WriteLine($"Score: {score3}, Grade: C");
}
else
{
    Console.WriteLine($"Score: {score3}, Grade: Fail");
}
//Score 4
if (score4 >= 80)
{
    Console.WriteLine($"Score: {score4}, Grade: A");
}
else if (score4 >= 60)
{
    Console.WriteLine($"Score: {score4}, Grade: B");
}
else if (score4 >= 50)
{
    Console.WriteLine($"Score: {score4}, Grade: C");
}
else
{
    Console.WriteLine($"Score: {score4}, Grade: Fail");
}

//Challenge 4
paidFees = true;
hasIDcard = true;
bool isStaff = false;
bool bookReserved = false;

bool canBorrow = (paidFees && hasIDcard) || (isStaff && !bookReserved);
Console.WriteLine($"Can borrow book: {canBorrow}");

// Challenge 5
paidFees = true;
hasIDcard = true;
hasDoneMatric = false;
hasDoneRegistration = false;
isCitizen = false;

bool fullyverified = paidFees && hasIDcard && (hasDoneMatric || hasDoneRegistration) || isCitizen && hasIDcard;
Console.WriteLine($"Fullyverified: {fullyverified}");

