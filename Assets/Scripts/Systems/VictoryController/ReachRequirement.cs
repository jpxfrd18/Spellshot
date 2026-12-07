public class ReachRequirement : Requirement
{

    public override bool PlayerReached(string tag)
    {
        if (tag == tagName)
        {
            currentCount++;

            if (currentCount >= targetCount)
            {
                isComplete = true;
            }
        }
        return isComplete;
    }

    public override string ToString()
    {
        if (tagName.Equals("Treasury"))
        {
            return $"Reach {tagName} {currentCount}/{targetCount}";
        }

        return $"Collect {tagName} {currentCount}/{targetCount}";
    }
}