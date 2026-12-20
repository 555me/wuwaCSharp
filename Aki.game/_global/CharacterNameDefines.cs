using System;
using UnrealEngine;

public class CharacterNameDefines : Singleton
{
	public FName NORMAL = new FName("Normal");

	public FName ABP_BASE = new FName("ABP_Base");

	public FName ABP_GAMEPLAY = new FName("ABP_Gameplay");

	public FName ABP_SPECIAL = new FName("ABP_Special");

	public FName ROOT_ROTATABLE = new FName("RootRotatable");

	public FName ROOT_X = new FName("RootX");

	public FName ROOT_Y = new FName("RootY");

	public FName ROOT_Z = new FName("RootZ");

	public FName ROOT_LOOK = new FName("RootLook");

	public FName SEAT_MORPH = new FName("SeatMorph");

	public FName BIP_001_SPINE = new FName("Bip001Spine");

	public FName BIP_001_HEAD = new FName("Bip001Head");

	public FName BIP_001_NECK = new FName("Bip001Neck");

	public FName NO_SLIDE = new FName("NoSlide");

	public FName NO_VAULT = new FName("NoVault");

	public FName INVALID_POS = new FName("InvalidPos");

	public FName ROOT = new FName("Root");

	public FName PAWN = new FName("Pawn");

	public FName VANISH_PAWN = new FName("VanishPawn");

	public FName ENABLE_MOVE_TRIGGER_TAG = new FName("EnableMoveTrigger");

	public FName HULU_SOCKET_NAME = new FName("HuluProp01");

	public FName HULU_GLIDEING_SOCKET_NAME = new FName("Bone_Piao012");

	public FName HULU_HAND_SOCKET_NAME = new FName("WeaponProp07");

	public FName HULU_EFFECT_SOCKET_NAME = new FName("WeaponProp02");

	public FName ELEMENT_EFFECT_SOCKET_NAME = new FName("Bip001RHand");

	public FName GLIDEING_SOCKETNAME = new FName("WeaponProp01");

	public FName CHAR_MESH_COMP_NAME = new FName("CharacterMesh0");

	public FName POINT_CLOUD_WORLD_COMP_NAME = new FName("KuroPointCloudWorldComponent");

	public FName WEAPON_MESH_COMP_NAME_0 = new FName("WeaponCase0");

	public FName WEAPON_MESH_COMP_NAME_1 = new FName("WeaponCase1");

	public FName WEAPON_MESH_COMP_NAME_2 = new FName("WeaponCase2");

	public FName HULU_MESH_COMP_NAME = new FName("HuluCase");

	public FName PARAGLIDING_MESH_COMP_NAME = new FName("OtherCase0");

	public FName SOAR_WING_MESH_COMP_NAME = new FName("GenericCase0");

	public FName KEEP_WEAPON_OUT_NAME = new FName("KeepWeaponOut");

	public FName PFT_NO_SPAWN = new FName("PFT_NoSpawn");

	public FName START_SECTION = new FName("Start");

	public FName END_SECTION = new FName("End");

	public FName LOOP_SECTION = new FName("Loop");

	public FName NULL_SECTION = new FName("Null");

	public FName DEFAULT_SLOT = new FName("DefaultSlot");

	public FName SEQUENCE_SLOT = new FName("KuroSequenceSlot");

	public FName FACE_SLOT = new FName("SeqFace");

	public FName DEFAULT_SECTION_NAME = new FName("Default");

	public FName ROLE_TRIGGER_NAME = new FName("RoleTrigger");

	public FName HULU_CASE = new FName("HuluCase");

	public FName HULU_PROP_01 = new FName("HuluProp01");

	public FName HIT_CASE_NAME = new FName("HitCase");

	public FName ANIM_INSTANCE_ROLE = new FName("KuroAnimInstanceRole");

	public FName ABP_BASEROLE = new FName("ABP_BaseRole_C");

	public FName ABP_BASEROLENPC = new FName("ABP_BaseRoleNpc_C");

	public FName ABP_MONSTERCOMMON = new FName("ABP_MonsterCommon_C");

	public FName ABP_BASEANIMAL = new FName("ABP_BaseAnimal_C");

	public FName ABP_BASERUNANIMAL = new FName("ABP_BaseRunAnimal_C");

	public FName ABP_TEAM_ROLE_BASE = new FName("ABP_TeamRole_Base_C");

	public FName BP_COMMONPET = new FName("BP_CommonPet_C");

	public FName BP_BASEANIMAL = new FName("BP_BaseAnimal_C");

	public FName BP_BASEITEM = new FName("BP_BaseItem_C");

	public FName BP_BASEVISION = new FName("BP_BaseVision_C");

	public FName CHANGE_SKELETAL_MATERIALS_COMP_NAME = new FName("KuroChangeSkeletalMaterialsComponent");

	public FName BATTLE_BUBBLE_DOME_COMP_NAME = new FName("Dome");

	public FName BATTLE_BUBBLE_PLANE_COMP_NAME = new FName("Plane");

	public FName BATTLE_BUBBLE_DOME_OUTWARD_COMP_NAME = new FName("DomeOutward");

	public FName BATTLE_BUBBLE_PLANE_OUTWARD_COMP_NAME = new FName("PlaneOutward");

	public FName BATTLE_BUBBLE_CAMERA_DOME_OUTWARD_COMP_NAME = new FName("CameraDomeOutward");

	public FName BATTLE_BUBBLE_CAMERA_PLANE_OUTWARD_COMP_NAME = new FName("CameraPlaneOutward");

	public FName BATTLE_BUBBLE_COLLISION_PROFILE = new FName("机甲气泡_场景_不可攀爬_挤相机");

	public FName BATTLE_BUBBLE_OUTWARD_COLLISION_PROFILE = new FName("机甲气泡_场景_不可攀爬_不挤相机");

	private static CharacterNameDefines? _instance;

	public static CharacterNameDefines Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CharacterNameDefines();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CharacterNameDefines? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static CharacterNameDefines()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public CharacterNameDefines()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
	}
}
