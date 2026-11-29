using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.Config;

public struct DangoBrawlRole : IFlatbufferObject
{
	private Table __p;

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

	public int ActivityId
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

	public int OccupationId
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

	public int WobblePlateId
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

	public bool NoSpeItemLimit
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int Gender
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

	public int SortIndex
	{
		get
		{
			int num = __p.__offset(16);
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
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Desc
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

	public string UnlockCondDesc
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

	public string RoleIcon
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

	public string RoleHoldIcon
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

	public string RoleSelIcon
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

	public string RoleBigIcon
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

	public string RoleBuffIcon
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoleUnlockIcon
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BagIcon
	{
		get
		{
			int num = __p.__offset(36);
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
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LogIcon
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

	public int QualityId
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string AttributesDescription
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

	public string SpineAtlasPath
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

	public string SpineSkeletonDataPath
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UnlockSpineAtlasPath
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

	public string UnlockSpineSkeletonDataPath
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

	public string UnlockSpineAnim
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

	public int ModelId
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string BlueprintPath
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

	public string ABpPath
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

	public string MontageIdle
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

	public string MontageAttack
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

	public string MontageAttackLoop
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

	public string MontageAttackEnd
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string MontageSuccess
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string MontageFail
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

	public int TrashTalkIdListLength
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string ShopIdleSpineAnim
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

	public int ShopTipsTalkIdListLength
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string ShopTipsTalkSpineAnim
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

	public int ShopTrashTalkIdListLength
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string ShopTrashTalkSpineAnim
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int ShopWeaponTalkIdListLength
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string ShopWeaponTalkSpineAnim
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

	public int ShopCostUpTalkIdListLength
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string ShopCostUpTalkSpineAnim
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

	public string WinFlowListName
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

	public int WinFlowId
	{
		get
		{
			int num = __p.__offset(96);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WinStateId
	{
		get
		{
			int num = __p.__offset(98);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string LoseFlowListName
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

	public int LoseFlowId
	{
		get
		{
			int num = __p.__offset(102);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LoseStateId
	{
		get
		{
			int num = __p.__offset(104);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string AudioRoleSelect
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

	public string AudioAttackStart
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

	public string AudioRoundWin
	{
		get
		{
			int num = __p.__offset(110);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AudioSettleDefeated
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

	public string HitDAPath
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static DangoBrawlRole GetRootAsDangoBrawlRole(ByteBuffer _bb)
	{
		return GetRootAsDangoBrawlRole(_bb, default);
	}

	public static DangoBrawlRole GetRootAsDangoBrawlRole(ByteBuffer _bb, DangoBrawlRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public DangoBrawlRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(18) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(20) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnlockCondDescBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetUnlockCondDescArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleIconBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetRoleIconArray()
	{
		return __p.__vector_as_array<byte>(24) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleHoldIconBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetRoleHoldIconArray()
	{
		return __p.__vector_as_array<byte>(26) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleSelIconBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetRoleSelIconArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleBigIconBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetRoleBigIconArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleBuffIconBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetRoleBuffIconArray()
	{
		return __p.__vector_as_array<byte>(32) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleUnlockIconBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetRoleUnlockIconArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBagIconBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetBagIconArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLogIconBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetLogIconArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAttributesDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetAttributesDescriptionArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpineAtlasPathBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetSpineAtlasPathArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetSpineSkeletonDataPathBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetSpineSkeletonDataPathArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnlockSpineAtlasPathBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetUnlockSpineAtlasPathArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnlockSpineSkeletonDataPathBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetUnlockSpineSkeletonDataPathArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public Span<byte> GetUnlockSpineAnimBytes()
	{
		return __p.__vector_as_span<byte>(54, 1);
	}

	public byte[] GetUnlockSpineAnimArray()
	{
		return __p.__vector_as_array<byte>(54) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBlueprintPathBytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetBlueprintPathArray()
	{
		return __p.__vector_as_array<byte>(58) ?? Array.Empty<byte>();
	}

	public Span<byte> GetABpPathBytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetABpPathArray()
	{
		return __p.__vector_as_array<byte>(60) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageIdleBytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetMontageIdleArray()
	{
		return __p.__vector_as_array<byte>(62) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageAttackBytes()
	{
		return __p.__vector_as_span<byte>(64, 1);
	}

	public byte[] GetMontageAttackArray()
	{
		return __p.__vector_as_array<byte>(64) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageAttackLoopBytes()
	{
		return __p.__vector_as_span<byte>(66, 1);
	}

	public byte[] GetMontageAttackLoopArray()
	{
		return __p.__vector_as_array<byte>(66) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageAttackEndBytes()
	{
		return __p.__vector_as_span<byte>(68, 1);
	}

	public byte[] GetMontageAttackEndArray()
	{
		return __p.__vector_as_array<byte>(68) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageSuccessBytes()
	{
		return __p.__vector_as_span<byte>(70, 1);
	}

	public byte[] GetMontageSuccessArray()
	{
		return __p.__vector_as_array<byte>(70) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMontageFailBytes()
	{
		return __p.__vector_as_span<byte>(72, 1);
	}

	public byte[] GetMontageFailArray()
	{
		return __p.__vector_as_array<byte>(72) ?? Array.Empty<byte>();
	}

	public int TrashTalkIdList(int j)
	{
		int num = __p.__offset(74);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTrashTalkIdListBytes()
	{
		return __p.__vector_as_span<int>(74, 4);
	}

	public int[] GetTrashTalkIdListArray()
	{
		return __p.__vector_as_array<int>(74) ?? Array.Empty<int>();
	}

	public Span<byte> GetShopIdleSpineAnimBytes()
	{
		return __p.__vector_as_span<byte>(76, 1);
	}

	public byte[] GetShopIdleSpineAnimArray()
	{
		return __p.__vector_as_array<byte>(76) ?? Array.Empty<byte>();
	}

	public int ShopTipsTalkIdList(int j)
	{
		int num = __p.__offset(78);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShopTipsTalkIdListBytes()
	{
		return __p.__vector_as_span<int>(78, 4);
	}

	public int[] GetShopTipsTalkIdListArray()
	{
		return __p.__vector_as_array<int>(78) ?? Array.Empty<int>();
	}

	public Span<byte> GetShopTipsTalkSpineAnimBytes()
	{
		return __p.__vector_as_span<byte>(80, 1);
	}

	public byte[] GetShopTipsTalkSpineAnimArray()
	{
		return __p.__vector_as_array<byte>(80) ?? Array.Empty<byte>();
	}

	public int ShopTrashTalkIdList(int j)
	{
		int num = __p.__offset(82);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShopTrashTalkIdListBytes()
	{
		return __p.__vector_as_span<int>(82, 4);
	}

	public int[] GetShopTrashTalkIdListArray()
	{
		return __p.__vector_as_array<int>(82) ?? Array.Empty<int>();
	}

	public Span<byte> GetShopTrashTalkSpineAnimBytes()
	{
		return __p.__vector_as_span<byte>(84, 1);
	}

	public byte[] GetShopTrashTalkSpineAnimArray()
	{
		return __p.__vector_as_array<byte>(84) ?? Array.Empty<byte>();
	}

	public int ShopWeaponTalkIdList(int j)
	{
		int num = __p.__offset(86);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShopWeaponTalkIdListBytes()
	{
		return __p.__vector_as_span<int>(86, 4);
	}

	public int[] GetShopWeaponTalkIdListArray()
	{
		return __p.__vector_as_array<int>(86) ?? Array.Empty<int>();
	}

	public Span<byte> GetShopWeaponTalkSpineAnimBytes()
	{
		return __p.__vector_as_span<byte>(88, 1);
	}

	public byte[] GetShopWeaponTalkSpineAnimArray()
	{
		return __p.__vector_as_array<byte>(88) ?? Array.Empty<byte>();
	}

	public int ShopCostUpTalkIdList(int j)
	{
		int num = __p.__offset(90);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShopCostUpTalkIdListBytes()
	{
		return __p.__vector_as_span<int>(90, 4);
	}

	public int[] GetShopCostUpTalkIdListArray()
	{
		return __p.__vector_as_array<int>(90) ?? Array.Empty<int>();
	}

	public Span<byte> GetShopCostUpTalkSpineAnimBytes()
	{
		return __p.__vector_as_span<byte>(92, 1);
	}

	public byte[] GetShopCostUpTalkSpineAnimArray()
	{
		return __p.__vector_as_array<byte>(92) ?? Array.Empty<byte>();
	}

	public Span<byte> GetWinFlowListNameBytes()
	{
		return __p.__vector_as_span<byte>(94, 1);
	}

	public byte[] GetWinFlowListNameArray()
	{
		return __p.__vector_as_array<byte>(94) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLoseFlowListNameBytes()
	{
		return __p.__vector_as_span<byte>(100, 1);
	}

	public byte[] GetLoseFlowListNameArray()
	{
		return __p.__vector_as_array<byte>(100) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAudioRoleSelectBytes()
	{
		return __p.__vector_as_span<byte>(106, 1);
	}

	public byte[] GetAudioRoleSelectArray()
	{
		return __p.__vector_as_array<byte>(106) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAudioAttackStartBytes()
	{
		return __p.__vector_as_span<byte>(108, 1);
	}

	public byte[] GetAudioAttackStartArray()
	{
		return __p.__vector_as_array<byte>(108) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAudioRoundWinBytes()
	{
		return __p.__vector_as_span<byte>(110, 1);
	}

	public byte[] GetAudioRoundWinArray()
	{
		return __p.__vector_as_array<byte>(110) ?? Array.Empty<byte>();
	}

	public Span<byte> GetAudioSettleDefeatedBytes()
	{
		return __p.__vector_as_span<byte>(112, 1);
	}

	public byte[] GetAudioSettleDefeatedArray()
	{
		return __p.__vector_as_array<byte>(112) ?? Array.Empty<byte>();
	}

	public Span<byte> GetHitDAPathBytes()
	{
		return __p.__vector_as_span<byte>(114, 1);
	}

	public byte[] GetHitDAPathArray()
	{
		return __p.__vector_as_array<byte>(114) ?? Array.Empty<byte>();
	}

	public int[] ShopCostUpTalkIdList()
	{
		return GetShopCostUpTalkIdListArray();
	}

	public IEnumerable<int> ShopCostUpTalkIdListIter()
	{
		int length = ShopCostUpTalkIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShopCostUpTalkIdList(i);
		}
	}

	public int[] ShopTipsTalkIdList()
	{
		return GetShopTipsTalkIdListArray();
	}

	public IEnumerable<int> ShopTipsTalkIdListIter()
	{
		int length = ShopTipsTalkIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShopTipsTalkIdList(i);
		}
	}

	public int[] ShopTrashTalkIdList()
	{
		return GetShopTrashTalkIdListArray();
	}

	public IEnumerable<int> ShopTrashTalkIdListIter()
	{
		int length = ShopTrashTalkIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShopTrashTalkIdList(i);
		}
	}

	public int[] ShopWeaponTalkIdList()
	{
		return GetShopWeaponTalkIdListArray();
	}

	public IEnumerable<int> ShopWeaponTalkIdListIter()
	{
		int length = ShopWeaponTalkIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return ShopWeaponTalkIdList(i);
		}
	}

	public int[] TrashTalkIdList()
	{
		return GetTrashTalkIdListArray();
	}

	public IEnumerable<int> TrashTalkIdListIter()
	{
		int length = TrashTalkIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return TrashTalkIdList(i);
		}
	}
}
