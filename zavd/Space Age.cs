public class SpaceAge
{
    private double seconds;

    public SpaceAge(int seconds)
    {
        this.seconds = seconds;
    }

    private double AgeOnPlanet(double orbitalPeriod)
    {
        double earthYear = 31557600;
        return seconds / earthYear / orbitalPeriod;
    }

    public double OnEarth()
    {
        return AgeOnPlanet(1.0);
    }

    public double OnMercury()
    {
        return AgeOnPlanet(0.2408467);
    }

    public double OnVenus()
    {
        return AgeOnPlanet(0.61519726);
    }

    public double OnMars()
    {
        return AgeOnPlanet(1.8808158);
    }

    public double OnJupiter()
    {
        return AgeOnPlanet(11.862615);
    }

    public double OnSaturn()
    {
        return AgeOnPlanet(29.447498);
    }

    public double OnUranus()
    {
        return AgeOnPlanet(84.016846);
    }

    public double OnNeptune()
    {
        return AgeOnPlanet(164.79132);
    }
}