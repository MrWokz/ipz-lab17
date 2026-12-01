using UnityEngine;

namespace Lab17
{
    /// <summary>Target: гра отримує напрям руху лише через цей інтерфейс.</summary>
    public interface IInputController
    {
        string SourceName { get; }
        Vector3 GetMoveDirection();
    }

    /// <summary>Adaptee: "стара" система вводу з іншим інтерфейсом (методи Is…Pressed).</summary>
    public class OldInputSystem
    {
        public bool IsForwardPressed() => Input.GetKey(KeyCode.W);
        public bool IsBackPressed() => Input.GetKey(KeyCode.S);
        public bool IsLeftPressed() => Input.GetKey(KeyCode.A);
        public bool IsRightPressed() => Input.GetKey(KeyCode.D);
    }

    /// <summary>Adapter: перетворює виклики OldInputSystem на IInputController.</summary>
    public class OldInputAdapter : IInputController
    {
        private readonly OldInputSystem old = new OldInputSystem();

        public string SourceName => "Стара система (WASD)";

        public Vector3 GetMoveDirection()
        {
            var dir = Vector3.zero;
            if (old.IsForwardPressed()) dir += Vector3.forward;
            if (old.IsBackPressed()) dir += Vector3.back;
            if (old.IsLeftPressed()) dir += Vector3.left;
            if (old.IsRightPressed()) dir += Vector3.right;
            return dir.normalized;
        }
    }

    /// <summary>Друге джерело вводу (імітація геймпада на стрілках) — реалізує IInputController напряму.</summary>
    public class ArrowKeysInput : IInputController
    {
        public string SourceName => "Нова система (стрілки / вісі)";

        public Vector3 GetMoveDirection()
        {
            var dir = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            return dir.normalized;
        }
    }

    /// <summary>Зміна джерела вводу не змінює логіку гравця.</summary>
    public class PlayerMover : MonoBehaviour
    {
        public float speed = 4f;
        private IInputController input = new OldInputAdapter();

        public void SetInput(IInputController newInput)
        {
            input = newInput;
            Debug.Log("Джерело вводу: " + input.SourceName);
        }

        void Update()
        {
            transform.position += input.GetMoveDirection() * speed * Time.deltaTime;
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 400, 25), "Джерело вводу: " + input.SourceName);
            if (GUI.Button(new Rect(10, 40, 220, 28), "Стара система (WASD)")) SetInput(new OldInputAdapter());
            if (GUI.Button(new Rect(235, 40, 220, 28), "Нова система (стрілки)")) SetInput(new ArrowKeysInput());
        }
    }
}
