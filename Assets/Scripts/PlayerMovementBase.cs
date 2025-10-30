using System;
using Scripts.UI;
using UnityEngine;
using UnityEngine.InputSystem;

// Edit script to fit 3D game, this is currently 2D

namespace Scripts.Gameplay.PlayerInput
{
    /*
     *  Handles player inputs by auto-subscribing to Move events in code.
     *  copied from demo, simplified for this project.
     *  https://github.mit.edu/MITGameLab/unity-game-design-intro
     */
    public class PlayerMovementBase : InputHandlerBase
    {
        protected Rigidbody2D cachedRigidbody;
        public float maxSpeed = 10f;
        public float speed = 4f;
        public float maxAcceleration = 10f;
        private Vector2 moveInput;

        protected override void Start()
        {
            base.Start();
            this.cachedRigidbody = this.GetComponent<Rigidbody2D>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            // If Move or Fire is null, there's a problem somewhere and we want an exception to tell us about it.
            this.Move.Enable();
            this.Attack.Enable();

        }

        protected override void OnDisable()
        {
            base.OnDisable();

            // If Move is null, no need to disable it.
            //  This can happen when exiting play mode in editor.
            this.Move?.Disable();
            this.Attack?.Disable();

        }

        protected override void Update()
        {
            base.Update();

            if (this.Attack.triggered)
            {
                // Debug.Log("R was pressed and Attack was triggered");
                // this.GetComponent<Player>().LaunchBullet();
            }
        }

        protected void FixedUpdate()
        {
            this.moveInput = this.Move?.ReadValue<Vector2>() ?? Vector2.zero;
            // float sign = Mathf.Sign(this.moveInput.x);
            float xInput = this.moveInput.x;
            float yInput = this.moveInput.y;
            float xVelocity = this.cachedRigidbody.linearVelocity.x;
            float yVelocity = this.cachedRigidbody.linearVelocity.y;
            float xSign = Mathf.Sign(xInput);
            float ySign = Mathf.Sign(yInput);
            Vector2 moveInputX = new Vector2(xInput, 0);
            Vector2 moveInputY = new Vector2(0, yInput);

            if (Mathf.Abs(xVelocity) < maxSpeed || xSign != Mathf.Sign(xVelocity))
            {
                this.cachedRigidbody.AddForce(moveInputX * (this.maxAcceleration * this.cachedRigidbody.mass), ForceMode2D.Force);
            }

            if (Mathf.Abs(yVelocity) < maxSpeed || ySign != Mathf.Sign(yVelocity))
            {
                this.cachedRigidbody.AddForce(moveInputY * (this.maxAcceleration * this.cachedRigidbody.mass), ForceMode2D.Force);
            }

        }


        // protected Vector2 GetMoveInput()
        // {
        //     return this._lastMoveInput ?? Vector2.zero;
        // }
    }
}