using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using Google.FlatBuffers;

namespace Aki.Config;

[GeneratePropertyAccessMethod(false, false, "string")]
[Obfuscation]
public struct RoleSkin : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<string, string>? UiCameraSettingOverridesCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RoleId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int GroupId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SuitWeaponSkinId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HeadId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int QualityId
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Name
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TitleName
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SubDecName
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TypeDescription
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AttributesDescription
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BgDescription
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string IconMiddle
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string IconSmall
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ItemAccessLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SortIndex
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RedDotDisableRule
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool ShowInBag
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string ObtainedShowDescription
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Icon
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FunctionDesc
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FirstObtainDesc
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Quality
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Tag
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoleHeadIconCircle
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoleHeadIconLarge
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoleHeadIconBig
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Card
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoleHeadIcon
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PreviewRoleCard
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BuyShopPreviewRoleCard
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FormationRoleCard
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int CardOffsetOnMechaHudLength
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CardScaleOnMechaHudLength
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string RoleStand
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SuitWeaponSkinColor
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoleObtainColor1
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoleObtainColor2
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RolePortrait
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int MeshId
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int UiMeshId
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string RoleBody
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UiScenePerformanceABP
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UiTeamABP
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FootStepState
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PayShopPreviewRoleTexturePath
	{
		get
		{
			int num = __p.__offset(94);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PayShopPreviewRoleTextureBgPath
	{
		get
		{
			int num = __p.__offset(96);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PayShopPreviewWeaponTexturePath
	{
		get
		{
			int num = __p.__offset(98);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PayShopPreviewBuyRoleTexturePath
	{
		get
		{
			int num = __p.__offset(100);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PayShopPreviewBuyRoleSuitWeaponTexturePath
	{
		get
		{
			int num = __p.__offset(102);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ShareTexturePath
	{
		get
		{
			int num = __p.__offset(104);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SpineSkeletonData
	{
		get
		{
			int num = __p.__offset(106);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SmallSpineAtlas
	{
		get
		{
			int num = __p.__offset(108);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SkinBuffLength
	{
		get
		{
			int num = __p.__offset(110);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string FormationSpineSkeletonData
	{
		get
		{
			int num = __p.__offset(112);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FormationSpineAtlas
	{
		get
		{
			int num = __p.__offset(114);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SpineParamLength
	{
		get
		{
			int num = __p.__offset(116);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public Vector? FormationOffset
	{
		get
		{
			int num = __p.__offset(118);
			if (num == 0)
			{
				return null;
			}
			return default(Vector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int UiCameraSettingOverridesLength
	{
		get
		{
			int num = __p.__offset(120);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int UiModelEquipTagsLength
	{
		get
		{
			int num = __p.__offset(122);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SpinePreviewBoundaryLength
	{
		get
		{
			int num = __p.__offset(124);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static RoleSkin GetRootAsRoleSkin(ByteBuffer _bb)
	{
		return GetRootAsRoleSkin(_bb, default);
	}

	public static RoleSkin GetRootAsRoleSkin(ByteBuffer _bb, RoleSkin obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public RoleSkin __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(16) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTitleNameBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetTitleNameArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSubDecNameBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetSubDecNameArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTypeDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetTypeDescriptionArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetBgDescriptionArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconMiddleBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetIconMiddleArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconSmallBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetIconSmallArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public int ItemAccess(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemAccessBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetItemAccessArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public Span<byte> GetObtainedShowDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetObtainedShowDescriptionArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFunctionDescBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetFunctionDescArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFirstObtainDescBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetFirstObtainDescArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTagBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetTagArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleHeadIconCircleBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetRoleHeadIconCircleArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleHeadIconLargeBytes()
	{
		return __p.__vector_as_span<byte>(54, 1);
	}

	public byte[] GetRoleHeadIconLargeArray()
	{
		return __p.__vector_as_array<byte>(54) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleHeadIconBigBytes()
	{
		return __p.__vector_as_span<byte>(56, 1);
	}

	public byte[] GetRoleHeadIconBigArray()
	{
		return __p.__vector_as_array<byte>(56) ?? Array.Empty<byte>();
	}

	public Span<byte> GetCardBytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetCardArray()
	{
		return __p.__vector_as_array<byte>(58) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleHeadIconBytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetRoleHeadIconArray()
	{
		return __p.__vector_as_array<byte>(60) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPreviewRoleCardBytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetPreviewRoleCardArray()
	{
		return __p.__vector_as_array<byte>(62) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBuyShopPreviewRoleCardBytes()
	{
		return __p.__vector_as_span<byte>(64, 1);
	}

	public byte[] GetBuyShopPreviewRoleCardArray()
	{
		return __p.__vector_as_array<byte>(64) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFormationRoleCardBytes()
	{
		return __p.__vector_as_span<byte>(66, 1);
	}

	public byte[] GetFormationRoleCardArray()
	{
		return __p.__vector_as_array<byte>(66) ?? Array.Empty<byte>();
	}

	public float CardOffsetOnMechaHud(int j)
	{
		int num = __p.__offset(68);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCardOffsetOnMechaHudBytes()
	{
		return __p.__vector_as_span<float>(68, 4);
	}

	public float[] GetCardOffsetOnMechaHudArray()
	{
		return __p.__vector_as_array<float>(68) ?? Array.Empty<float>();
	}

	public float CardScaleOnMechaHud(int j)
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetCardScaleOnMechaHudBytes()
	{
		return __p.__vector_as_span<float>(70, 4);
	}

	public float[] GetCardScaleOnMechaHudArray()
	{
		return __p.__vector_as_array<float>(70) ?? Array.Empty<float>();
	}

	public Span<byte> GetRoleStandBytes()
	{
		return __p.__vector_as_span<byte>(72, 1);
	}

	public byte[] GetRoleStandArray()
	{
		return __p.__vector_as_array<byte>(72) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSuitWeaponSkinColorBytes()
	{
		return __p.__vector_as_span<byte>(74, 1);
	}

	public byte[] GetSuitWeaponSkinColorArray()
	{
		return __p.__vector_as_array<byte>(74) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleObtainColor1Bytes()
	{
		return __p.__vector_as_span<byte>(76, 1);
	}

	public byte[] GetRoleObtainColor1Array()
	{
		return __p.__vector_as_array<byte>(76) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleObtainColor2Bytes()
	{
		return __p.__vector_as_span<byte>(78, 1);
	}

	public byte[] GetRoleObtainColor2Array()
	{
		return __p.__vector_as_array<byte>(78) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRolePortraitBytes()
	{
		return __p.__vector_as_span<byte>(80, 1);
	}

	public byte[] GetRolePortraitArray()
	{
		return __p.__vector_as_array<byte>(80) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleBodyBytes()
	{
		return __p.__vector_as_span<byte>(86, 1);
	}

	public byte[] GetRoleBodyArray()
	{
		return __p.__vector_as_array<byte>(86) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUiScenePerformanceABPBytes()
	{
		return __p.__vector_as_span<byte>(88, 1);
	}

	public byte[] GetUiScenePerformanceABPArray()
	{
		return __p.__vector_as_array<byte>(88) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUiTeamABPBytes()
	{
		return __p.__vector_as_span<byte>(90, 1);
	}

	public byte[] GetUiTeamABPArray()
	{
		return __p.__vector_as_array<byte>(90) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFootStepStateBytes()
	{
		return __p.__vector_as_span<byte>(92, 1);
	}

	public byte[] GetFootStepStateArray()
	{
		return __p.__vector_as_array<byte>(92) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPayShopPreviewRoleTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(94, 1);
	}

	public byte[] GetPayShopPreviewRoleTexturePathArray()
	{
		return __p.__vector_as_array<byte>(94) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPayShopPreviewRoleTextureBgPathBytes()
	{
		return __p.__vector_as_span<byte>(96, 1);
	}

	public byte[] GetPayShopPreviewRoleTextureBgPathArray()
	{
		return __p.__vector_as_array<byte>(96) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPayShopPreviewWeaponTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(98, 1);
	}

	public byte[] GetPayShopPreviewWeaponTexturePathArray()
	{
		return __p.__vector_as_array<byte>(98) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPayShopPreviewBuyRoleTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(100, 1);
	}

	public byte[] GetPayShopPreviewBuyRoleTexturePathArray()
	{
		return __p.__vector_as_array<byte>(100) ?? Array.Empty<byte>();
	}

	public Span<byte> GetPayShopPreviewBuyRoleSuitWeaponTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(102, 1);
	}

	public byte[] GetPayShopPreviewBuyRoleSuitWeaponTexturePathArray()
	{
		return __p.__vector_as_array<byte>(102) ?? Array.Empty<byte>();
	}

	public Span<byte> GetShareTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(104, 1);
	}

	public byte[] GetShareTexturePathArray()
	{
		return __p.__vector_as_array<byte>(104) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpineSkeletonDataBytes()
	{
		return __p.__vector_as_span<byte>(106, 1);
	}

	public byte[] GetSpineSkeletonDataArray()
	{
		return __p.__vector_as_array<byte>(106) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSmallSpineAtlasBytes()
	{
		return __p.__vector_as_span<byte>(108, 1);
	}

	public byte[] GetSmallSpineAtlasArray()
	{
		return __p.__vector_as_array<byte>(108) ?? Array.Empty<byte>();
	}

	public long SkinBuff(int j)
	{
		int num = __p.__offset(110);
		return (long)((num != 0) ? __p.bb.GetDouble(__p.__vector(num) + j * 8) : 0.0);
	}

	public Span<long> GetSkinBuffBytes()
	{
		return MemoryMarshal.Cast<double, long>(__p.__vector_as_span<double>(110, 8));
	}

	public long[] GetSkinBuffArray()
	{
		return Array.ConvertAll(__p.__vector_as_array<double>(110) ?? Array.Empty<double>(), (double x) => (long)x);
	}

	public Span<byte> GetFormationSpineSkeletonDataBytes()
	{
		return __p.__vector_as_span<byte>(112, 1);
	}

	public byte[] GetFormationSpineSkeletonDataArray()
	{
		return __p.__vector_as_array<byte>(112) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFormationSpineAtlasBytes()
	{
		return __p.__vector_as_span<byte>(114, 1);
	}

	public byte[] GetFormationSpineAtlasArray()
	{
		return __p.__vector_as_array<byte>(114) ?? Array.Empty<byte>();
	}

	public float SpineParam(int j)
	{
		int num = __p.__offset(116);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetSpineParamBytes()
	{
		return __p.__vector_as_span<float>(116, 4);
	}

	public float[] GetSpineParamArray()
	{
		return __p.__vector_as_array<float>(116) ?? Array.Empty<float>();
	}

	public DicStringString? UiCameraSettingOverrides(int j)
	{
		int num = __p.__offset(120);
		if (num == 0)
		{
			return null;
		}
		return default(DicStringString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string UiModelEquipTags(int j)
	{
		int num = __p.__offset(122);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int SpinePreviewBoundary(int j)
	{
		int num = __p.__offset(124);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpinePreviewBoundaryBytes()
	{
		return __p.__vector_as_span<int>(124, 4);
	}

	public int[] GetSpinePreviewBoundaryArray()
	{
		return __p.__vector_as_array<int>(124) ?? Array.Empty<int>();
	}

	public bool TryGetMember(string key, out string value)
	{
		switch (key)
		{
		case "Name":
			value = Name;
			return true;
		case "TitleName":
			value = TitleName;
			return true;
		case "SubDecName":
			value = SubDecName;
			return true;
		case "TypeDescription":
			value = TypeDescription;
			return true;
		case "AttributesDescription":
			value = AttributesDescription;
			return true;
		case "BgDescription":
			value = BgDescription;
			return true;
		case "IconMiddle":
			value = IconMiddle;
			return true;
		case "IconSmall":
			value = IconSmall;
			return true;
		case "ObtainedShowDescription":
			value = ObtainedShowDescription;
			return true;
		case "Icon":
			value = Icon;
			return true;
		case "FunctionDesc":
			value = FunctionDesc;
			return true;
		case "FirstObtainDesc":
			value = FirstObtainDesc;
			return true;
		case "Tag":
			value = Tag;
			return true;
		case "RoleHeadIconCircle":
			value = RoleHeadIconCircle;
			return true;
		case "RoleHeadIconLarge":
			value = RoleHeadIconLarge;
			return true;
		case "RoleHeadIconBig":
			value = RoleHeadIconBig;
			return true;
		case "Card":
			value = Card;
			return true;
		case "RoleHeadIcon":
			value = RoleHeadIcon;
			return true;
		case "PreviewRoleCard":
			value = PreviewRoleCard;
			return true;
		case "BuyShopPreviewRoleCard":
			value = BuyShopPreviewRoleCard;
			return true;
		case "FormationRoleCard":
			value = FormationRoleCard;
			return true;
		case "RoleStand":
			value = RoleStand;
			return true;
		case "SuitWeaponSkinColor":
			value = SuitWeaponSkinColor;
			return true;
		case "RoleObtainColor1":
			value = RoleObtainColor1;
			return true;
		case "RoleObtainColor2":
			value = RoleObtainColor2;
			return true;
		case "RolePortrait":
			value = RolePortrait;
			return true;
		case "RoleBody":
			value = RoleBody;
			return true;
		case "UiScenePerformanceABP":
			value = UiScenePerformanceABP;
			return true;
		case "UiTeamABP":
			value = UiTeamABP;
			return true;
		case "FootStepState":
			value = FootStepState;
			return true;
		case "PayShopPreviewRoleTexturePath":
			value = PayShopPreviewRoleTexturePath;
			return true;
		case "PayShopPreviewRoleTextureBgPath":
			value = PayShopPreviewRoleTextureBgPath;
			return true;
		case "PayShopPreviewWeaponTexturePath":
			value = PayShopPreviewWeaponTexturePath;
			return true;
		case "PayShopPreviewBuyRoleTexturePath":
			value = PayShopPreviewBuyRoleTexturePath;
			return true;
		case "PayShopPreviewBuyRoleSuitWeaponTexturePath":
			value = PayShopPreviewBuyRoleSuitWeaponTexturePath;
			return true;
		case "ShareTexturePath":
			value = ShareTexturePath;
			return true;
		case "SpineSkeletonData":
			value = SpineSkeletonData;
			return true;
		case "SmallSpineAtlas":
			value = SmallSpineAtlas;
			return true;
		case "FormationSpineSkeletonData":
			value = FormationSpineSkeletonData;
			return true;
		case "FormationSpineAtlas":
			value = FormationSpineAtlas;
			return true;
		default:
			value = null;
			return false;
		}
	}

	public float[] CardOffsetOnMechaHud()
	{
		return GetCardOffsetOnMechaHudArray();
	}

	public IEnumerable<float> CardOffsetOnMechaHudIter()
	{
		int length = CardOffsetOnMechaHudLength;
		for (int i = 0; i < length; i++)
		{
			yield return CardOffsetOnMechaHud(i);
		}
	}

	public float[] CardScaleOnMechaHud()
	{
		return GetCardScaleOnMechaHudArray();
	}

	public IEnumerable<float> CardScaleOnMechaHudIter()
	{
		int length = CardScaleOnMechaHudLength;
		for (int i = 0; i < length; i++)
		{
			yield return CardScaleOnMechaHud(i);
		}
	}

	public int[] ItemAccess()
	{
		return GetItemAccessArray();
	}

	public IEnumerable<int> ItemAccessIter()
	{
		int length = ItemAccessLength;
		for (int i = 0; i < length; i++)
		{
			yield return ItemAccess(i);
		}
	}

	public long[] SkinBuff()
	{
		return GetSkinBuffArray();
	}

	public IEnumerable<long> SkinBuffIter()
	{
		int length = SkinBuffLength;
		for (int i = 0; i < length; i++)
		{
			yield return SkinBuff(i);
		}
	}

	public float[] SpineParam()
	{
		return GetSpineParamArray();
	}

	public IEnumerable<float> SpineParamIter()
	{
		int length = SpineParamLength;
		for (int i = 0; i < length; i++)
		{
			yield return SpineParam(i);
		}
	}

	public int[] SpinePreviewBoundary()
	{
		return GetSpinePreviewBoundaryArray();
	}

	public IEnumerable<int> SpinePreviewBoundaryIter()
	{
		int length = SpinePreviewBoundaryLength;
		for (int i = 0; i < length; i++)
		{
			yield return SpinePreviewBoundary(i);
		}
	}

	public Dictionary<string, string> UiCameraSettingOverrides()
	{
		return UiCameraSettingOverridesIter().ToDictionary((DicStringString element) => element.Key, (DicStringString element) => element.Value);
	}

	public IEnumerable<DicStringString> UiCameraSettingOverridesIter()
	{
		int length = UiCameraSettingOverridesLength;
		for (int i = 0; i < length; i++)
		{
			DicStringString? dicStringString = UiCameraSettingOverrides(i);
			if (dicStringString.HasValue)
			{
				yield return dicStringString.Value;
			}
		}
	}

	public string[] UiModelEquipTags()
	{
		return UiModelEquipTagsIter().ToArray();
	}

	public IEnumerable<string> UiModelEquipTagsIter()
	{
		int length = UiModelEquipTagsLength;
		for (int i = 0; i < length; i++)
		{
			string text = UiModelEquipTags(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string? GetUiCameraSettingOverrides(string key)
	{
		EnsureUiCameraSettingOverridesCacheIfNeeded();
		if (!UiCameraSettingOverridesCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureUiCameraSettingOverridesCacheIfNeeded()
	{
		if (UiCameraSettingOverridesCache == null)
		{
			UiCameraSettingOverridesCache = UiCameraSettingOverridesIter().ToFrozenDictionary((DicStringString kvp) => kvp.Key, (DicStringString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<string, string> GetUiCameraSettingOverridesFrozenDict()
	{
		EnsureUiCameraSettingOverridesCacheIfNeeded();
		return UiCameraSettingOverridesCache;
	}
}
