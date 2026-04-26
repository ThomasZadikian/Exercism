class Lasagna
{
    public int ExpectedMinutesInOven()
    {
        return 40; 
    }

    public int RemainingMinutesInOven(int minutes)
    {
        return this.ExpectedMinutesInOven() - minutes; 
    }

    public int PreparationTimeInMinutes(int minute)
    {
        return minute + minute ; 
    }

    public int ElapsedTimeInMinutes(int numberOfLayer, int minutesForOven)
    {
        return (numberOfLayer *2) + minutesForOven; 
    }
}
