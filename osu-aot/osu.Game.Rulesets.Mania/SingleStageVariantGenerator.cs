// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using osu.Framework.Input.Bindings;

namespace osu.Game.Rulesets.Mania
{
    public class SingleStageVariantGenerator
    {
        private readonly int variant;
        private readonly InputKey[] leftKeys;
        private readonly InputKey[] rightKeys;

        public SingleStageVariantGenerator(int variant)
        {
            this.variant = variant;

            // 10K is special because it expands towards the centre of the keyboard (V/N), rather than towards the edges of the keyboard.
            if (variant == 10)
            {
                leftKeys = new[] { InputKey.A, InputKey.S, InputKey.D, InputKey.F, InputKey.V };
                rightKeys = new[] { InputKey.N, InputKey.J, InputKey.K, InputKey.L, InputKey.Semicolon };
            }
            else
            {
                leftKeys = new[] { InputKey.A, InputKey.S, InputKey.D, InputKey.F };
                rightKeys = new[] { InputKey.J, InputKey.K, InputKey.L, InputKey.Semicolon };
            }
        }

        public IEnumerable<KeyBinding> GenerateMappings()
        {
            var bindings = new VariantMappingGenerator
            {
                LeftKeys = leftKeys,
                RightKeys = rightKeys,
                SpecialKey = InputKey.Space,
            }.GenerateKeyBindingsFor(variant);

#if XBOX
            InputKey[] controller = variant switch
            {
                1 => new[] { InputKey.Joystick2 },
                2 => new[] { InputKey.Joystick5, InputKey.Joystick6 },
                3 => new[] { InputKey.Joystick5, InputKey.Joystick2, InputKey.Joystick6 },
                4 => new[] { InputKey.Joystick5, InputKey.JoystickAxis3Positive, InputKey.JoystickAxis6Positive, InputKey.Joystick6 },
                5 => new[] { InputKey.Joystick5, InputKey.JoystickAxis3Positive, InputKey.Joystick2, InputKey.JoystickAxis6Positive, InputKey.Joystick6 },
                6 => new[] { InputKey.Joystick5, InputKey.JoystickAxis3Positive, InputKey.Joystick1, InputKey.Joystick3, InputKey.JoystickAxis6Positive, InputKey.Joystick6 },
                7 => new[] { InputKey.Joystick5, InputKey.JoystickAxis3Positive, InputKey.Joystick1, InputKey.Joystick2, InputKey.Joystick3, InputKey.JoystickAxis6Positive, InputKey.Joystick6 },
                8 => new[] { InputKey.Joystick5, InputKey.JoystickAxis3Positive, InputKey.Joystick1, InputKey.Joystick4, InputKey.Joystick2, InputKey.Joystick3, InputKey.JoystickAxis6Positive, InputKey.Joystick6 },
                _ => System.Array.Empty<InputKey>(),
            };

            if (controller.Length == variant)
            {
                var result = new List<KeyBinding>();
                int index = 0;

                // Preserve both original binding slots.
                // Append a third slot for Xbox controller input.
                foreach (var binding in bindings)
                {
                    result.Add(binding);

                    if (index % 2 != 0)
                    {
                        result.Add(new KeyBinding(
                            controller[index / 2],
                            (ManiaAction)(index / 2)));
                    }

                    index++;
                }

                return result;
            }
#endif

            return bindings;
        }
    }
}
