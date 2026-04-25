using Com.IsartDigital.F2P.Player.PlayerProfiles;
using UnityEditor;
using UnityEngine;

//Author: Clément DUCROQUET

namespace Com.IsartDigital.Editors
{
    [CustomEditor(typeof(PlayerArchitecture))]
    public class PlayerCustomEditor : Editor
    {
        #region Editor Settings

        private const uint TITLE_SPACING = 7;
        private const uint ITEM_SPACING = 1;
        private const uint SECTION_SPACING = 25;

        private const string SPEED_HEADER = "Speed";
        private const string ROTATION_HEADER = "Rotation";
        private const string SHIELD_HEADER = "Shield";
        private const string COLLISION_HEADER = "Collision";
        private const string POWER_HEADER = "Power";

        #endregion

        #region Object Properties

        private const string MOVING_SPEED_PROPERTY_NAME = "_MovingSpeed";
        private const string ROTATION_SPEED_PROPERTY_NAME = "_RotationSpeed";
        private const string BALL_COLLISION_KNOCKBACK_DISTANCE_PROPERTY_NAME = "_BallCollisionKnockbackDistance";
        private const string BALL_COLLISION_KNOCKBACK_DURATION_PROPERTY_NAME = "_BallCollisionKnockbackDuration";
        private const string SHIELD_LOCK_DURATION_PROPERTY_NAME = "_ShieldLockDuration";
        private const string SHIELD_RELEASE_SPEED_MULTIPLIER_PROPERTY_NAME = "_ShieldReleaseSpeedMultiplier";
        private const string SHIELD_CATCH_KNOCKBACK_DISTANCE_PROPERTY_NAME = "_ShieldCatchKnockbackDistance";
        private const string SHIELD_CATCH_KNOCKBACK_DURATION_PROPERTY_NAME = "_ShieldCatchKnockbackDuration";
        private const string BALL_REDIRECT_SPEED_MULTIPLIER_PROPERTY_NAME = "_BallRedirectSpeedMultiplier";
        private const string PLAYER_COLLISION_KNOCKBACK_DISTANCE_PROPERTY_NAME = "_PlayerCollisionKnockbackDistance";
        private const string PLAYER_COLLISION_KNOCKBACK_DURATION_PROPERTY_NAME = "_PlayerCollisionKnockbackDuration";
        private const string POWER_PROPERTY_NAME = "_Power";
        private const string IS_STACK_ENABLED_PROPERTY_NAME = "_IsStackingEnabled";
        private const string MAX_STACK_PROPERTY_NAME = "_MaxStack";
        private const string COLOR_ATTRIBUTE = "_UIColor";
        private const string IMAGE_LINKED = "_Image";
        private const string CHARACTER_NAME = "_Name";
        private const string PASSIVE_DESCRIPTION = "_PassiveDesc";

        #endregion

        #region Tab Management

        private const string TAB_A_NAME = "Character";
        private const string TAB_B_NAME = "Equipment";
        private const string TAB_C_NAME = "Power Settings";
        private const string TAB_D_NAME = "UI";

        private int currentTabIndex;
        private string[] tabs = new string[] { TAB_A_NAME, TAB_B_NAME, TAB_C_NAME, TAB_D_NAME };

        #endregion

        public override void OnInspectorGUI()
        {
            //To work with the last version of the serializedObject.
            serializedObject.Update();

            //Tab Management
            currentTabIndex = GUILayout.Toolbar(currentTabIndex, tabs);

            switch(currentTabIndex)
            {
                case 0:
                    //Title
                    EditorGUILayout.LabelField(SPEED_HEADER, EditorStyles.boldLabel);
                    EditorGUILayout.Space(TITLE_SPACING);

                    //Fields
                    EditorGUILayout.PropertyField(serializedObject.FindProperty(MOVING_SPEED_PROPERTY_NAME));
                    EditorGUILayout.Space(ITEM_SPACING);

                    //Title
                    EditorGUILayout.LabelField(ROTATION_HEADER, EditorStyles.boldLabel);
                    EditorGUILayout.Space(TITLE_SPACING);

                    EditorGUILayout.PropertyField(serializedObject.FindProperty(ROTATION_SPEED_PROPERTY_NAME));
                    break;
                
                case 1:
                    //Title
                    EditorGUILayout.LabelField(SHIELD_HEADER, EditorStyles.boldLabel);
                    EditorGUILayout.Space(TITLE_SPACING);

                    //Fields
                    EditorGUILayout.PropertyField(serializedObject.FindProperty(SHIELD_LOCK_DURATION_PROPERTY_NAME));
                    EditorGUILayout.Space(ITEM_SPACING);

                    EditorGUILayout.PropertyField(serializedObject.FindProperty(SHIELD_RELEASE_SPEED_MULTIPLIER_PROPERTY_NAME));
                    EditorGUILayout.Space(ITEM_SPACING);

                    EditorGUILayout.PropertyField(serializedObject.FindProperty(SHIELD_CATCH_KNOCKBACK_DISTANCE_PROPERTY_NAME));
                    EditorGUILayout.Space(ITEM_SPACING);

                    EditorGUILayout.PropertyField(serializedObject.FindProperty(SHIELD_CATCH_KNOCKBACK_DURATION_PROPERTY_NAME));
                    break;
                
                case 2:
                    //Title
                    EditorGUILayout.LabelField(COLLISION_HEADER, EditorStyles.boldLabel);
                    EditorGUILayout.Space(TITLE_SPACING);

                    //Fields
                    EditorGUILayout.PropertyField(serializedObject.FindProperty(BALL_COLLISION_KNOCKBACK_DISTANCE_PROPERTY_NAME));
                    EditorGUILayout.Space(ITEM_SPACING);

                    EditorGUILayout.PropertyField(serializedObject.FindProperty(BALL_COLLISION_KNOCKBACK_DURATION_PROPERTY_NAME));
                    EditorGUILayout.Space(ITEM_SPACING);

                    EditorGUILayout.PropertyField(serializedObject.FindProperty(BALL_REDIRECT_SPEED_MULTIPLIER_PROPERTY_NAME));
                    EditorGUILayout.Space(ITEM_SPACING);

                    EditorGUILayout.PropertyField(serializedObject.FindProperty(PLAYER_COLLISION_KNOCKBACK_DISTANCE_PROPERTY_NAME));
                    EditorGUILayout.Space(ITEM_SPACING);

                    EditorGUILayout.PropertyField(serializedObject.FindProperty(PLAYER_COLLISION_KNOCKBACK_DURATION_PROPERTY_NAME));
                    EditorGUILayout.Space(SECTION_SPACING);

                    //Title
                    EditorGUILayout.LabelField(POWER_HEADER, EditorStyles.boldLabel);
                    EditorGUILayout.Space(TITLE_SPACING);

                    //Fields
                    EditorGUILayout.PropertyField(serializedObject.FindProperty(IS_STACK_ENABLED_PROPERTY_NAME));

                    if (serializedObject.FindProperty(IS_STACK_ENABLED_PROPERTY_NAME).boolValue == true)
                        EditorGUILayout.PropertyField(serializedObject.FindProperty(MAX_STACK_PROPERTY_NAME));

                    EditorGUILayout.PropertyField(serializedObject.FindProperty(POWER_PROPERTY_NAME));
                    break;

                case 3:
                    EditorGUILayout.LabelField(SPEED_HEADER, EditorStyles.boldLabel);
                    EditorGUILayout.Space(TITLE_SPACING);

                    EditorGUILayout.PropertyField(serializedObject.FindProperty(CHARACTER_NAME));
                    EditorGUILayout.Space(ITEM_SPACING);
                    EditorGUILayout.PropertyField(serializedObject.FindProperty(COLOR_ATTRIBUTE));
                    EditorGUILayout.Space(ITEM_SPACING);
                    EditorGUILayout.PropertyField(serializedObject.FindProperty(IMAGE_LINKED));
                    EditorGUILayout.Space(ITEM_SPACING);
                    EditorGUILayout.PropertyField(serializedObject.FindProperty(PASSIVE_DESCRIPTION));

                    break;
            }

            //Save
            serializedObject.ApplyModifiedProperties();
        }
    }
}
