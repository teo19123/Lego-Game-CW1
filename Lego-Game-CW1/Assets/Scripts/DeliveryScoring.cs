public static class DeliveryScoring
{
    public static int GetPoints(float elapsedSeconds)
    {
        if (elapsedSeconds < 30f)
            return 100;

        if (elapsedSeconds < 50f)
            return 60;

        return 30;
    }
}
