using NUnit.Framework;
using System.Diagnostics;

public class NewTestScript
{
    [Test]
    public void Add_TwoNumbers_ReturnSum()
    {
        Assert.That(5, Is.EqualTo(2 + 3));
    }

    [Test]
    public void Player_Input_TogglesHeldDownFlag()
    {

    }
}
