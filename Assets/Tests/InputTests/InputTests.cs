using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class InputTests : InputTestFixture
{
    GameObject player = Resources.Load<GameObject>("Player");
    Touchscreen touchscreen;

    public override void Setup()
    {
        SceneManager.LoadScene("Scenes/Main");
        base.Setup();
        touchscreen = InputSystem.AddDevice<Touchscreen>();
    }

    [Test]
    public void CanPressButtonOnGamepad()
    {
        var gamepad = InputSystem.AddDevice<Gamepad>();
        Press(gamepad.buttonSouth);
    }

    [Test]
    public void CanPressOnTouchscreen()
    {
        BeginTouch(0, new Vector2(0.0f, 0.0f), false, touchscreen, -1);
    }

    [Test]
    public void TestPlayerInstantiation()
    {
        GameObject playerInstance = GameObject.Instantiate(player, Vector3.zero, Quaternion.identity);
        Assert.That(playerInstance, !Is.Null);
    }

    [UnityTest]
    public IEnumerator TestJetpackRise()
    {
        GameObject playerInstance = GameObject.Instantiate(player, Vector3.zero, Quaternion.identity);
        BeginTouch(0, new Vector2(0.0f, 0.0f), false, touchscreen, -1);
        yield return new WaitForSeconds(1f);
        EndTouch(0, new Vector2(0.0f, 0.0f), new Vector2(0.0f, 0.0f), false, touchscreen, -1);

        Assert.That(playerInstance.transform.position.y, Is.GreaterThan(1.0f));
    }

    [UnityTest]
    public IEnumerator TestFallAfterJetpackRise()
    {
        GameObject playerInstance = GameObject.Instantiate(player, Vector3.zero, Quaternion.identity);
        BeginTouch(0, new Vector2(0.0f, 0.0f), false, touchscreen, -1);
        yield return new WaitForSeconds(1f);
        EndTouch(0, new Vector2(0.0f, 0.0f), new Vector2(0.0f, 0.0f), false, touchscreen, -1);

        float yValueAfterEndTouch = playerInstance.transform.position.y;

        yield return new WaitForSeconds(2.0f);

        Assert.That(playerInstance.transform.position.y, Is.LessThan(yValueAfterEndTouch));
    }
}
