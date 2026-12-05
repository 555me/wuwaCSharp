using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct PhantomBattleCardRole : IFlatbufferObject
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

	public int RoleConfigId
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

	public int Type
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

	public int DropId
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

	public int ActiveSkillIdLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PassiveSkillIdLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SkillIconListLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SkillNameListLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SkillDescListLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SkillDescParamsListLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PassiveSkillIconListLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PassiveSkillNameListLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PassiveSkillDescListLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PassiveSkillDescParamsListLength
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

	public string UnlockConditionTip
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

	public string RoleSkillTexture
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

	public string RoleHeadTexture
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

	public string RoleSpinePrefabPath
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

	public string RoleTexture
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

	public string RoleMaskTexture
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

	public string LightTextureColor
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

	public string RolePreviewTexture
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

	public bool IsTrail
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string BgDesc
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static PhantomBattleCardRole GetRootAsPhantomBattleCardRole(ByteBuffer _bb)
	{
		return GetRootAsPhantomBattleCardRole(_bb, default);
	}

	public static PhantomBattleCardRole GetRootAsPhantomBattleCardRole(ByteBuffer _bb, PhantomBattleCardRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public PhantomBattleCardRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ActiveSkillId(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetActiveSkillIdBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetActiveSkillIdArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public int PassiveSkillId(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPassiveSkillIdBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetPassiveSkillIdArray()
	{
		return __p.__vector_as_array<int>(16) ?? Array.Empty<int>();
	}

	public string SkillIconList(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string SkillNameList(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string SkillDescList(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public StringArray? SkillDescParamsList(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(StringArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public string PassiveSkillIconList(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string PassiveSkillNameList(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string PassiveSkillDescList(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public StringArray? PassiveSkillDescParamsList(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(StringArray).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetUnlockConditionTipBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetUnlockConditionTipArray()
	{
		return __p.__vector_as_array<byte>(34) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleSkillTextureBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetRoleSkillTextureArray()
	{
		return __p.__vector_as_array<byte>(36) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleHeadTextureBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetRoleHeadTextureArray()
	{
		return __p.__vector_as_array<byte>(38) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleSpinePrefabPathBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetRoleSpinePrefabPathArray()
	{
		return __p.__vector_as_array<byte>(40) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleTextureBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetRoleTextureArray()
	{
		return __p.__vector_as_array<byte>(42) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRoleMaskTextureBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetRoleMaskTextureArray()
	{
		return __p.__vector_as_array<byte>(44) ?? Array.Empty<byte>();
	}

	public Span<byte> GetLightTextureColorBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetLightTextureColorArray()
	{
		return __p.__vector_as_array<byte>(46) ?? Array.Empty<byte>();
	}

	public Span<byte> GetRolePreviewTextureBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetRolePreviewTextureArray()
	{
		return __p.__vector_as_array<byte>(48) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBgDescBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetBgDescArray()
	{
		return __p.__vector_as_array<byte>(52) ?? Array.Empty<byte>();
	}

	public int[] ActiveSkillId()
	{
		return GetActiveSkillIdArray();
	}

	public IEnumerable<int> ActiveSkillIdIter()
	{
		int length = ActiveSkillIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return ActiveSkillId(i);
		}
	}

	public string[] PassiveSkillDescList()
	{
		return PassiveSkillDescListIter().ToArray();
	}

	public IEnumerable<string> PassiveSkillDescListIter()
	{
		int length = PassiveSkillDescListLength;
		for (int i = 0; i < length; i++)
		{
			string text = PassiveSkillDescList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public StringArray[] PassiveSkillDescParamsList()
	{
		return PassiveSkillDescParamsListIter().ToArray();
	}

	public IEnumerable<StringArray> PassiveSkillDescParamsListIter()
	{
		int length = PassiveSkillDescParamsListLength;
		for (int i = 0; i < length; i++)
		{
			StringArray? stringArray = PassiveSkillDescParamsList(i);
			if (stringArray.HasValue)
			{
				yield return stringArray.Value;
			}
		}
	}

	public string[] PassiveSkillIconList()
	{
		return PassiveSkillIconListIter().ToArray();
	}

	public IEnumerable<string> PassiveSkillIconListIter()
	{
		int length = PassiveSkillIconListLength;
		for (int i = 0; i < length; i++)
		{
			string text = PassiveSkillIconList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] PassiveSkillId()
	{
		return GetPassiveSkillIdArray();
	}

	public IEnumerable<int> PassiveSkillIdIter()
	{
		int length = PassiveSkillIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return PassiveSkillId(i);
		}
	}

	public string[] PassiveSkillNameList()
	{
		return PassiveSkillNameListIter().ToArray();
	}

	public IEnumerable<string> PassiveSkillNameListIter()
	{
		int length = PassiveSkillNameListLength;
		for (int i = 0; i < length; i++)
		{
			string text = PassiveSkillNameList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] SkillDescList()
	{
		return SkillDescListIter().ToArray();
	}

	public IEnumerable<string> SkillDescListIter()
	{
		int length = SkillDescListLength;
		for (int i = 0; i < length; i++)
		{
			string text = SkillDescList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public StringArray[] SkillDescParamsList()
	{
		return SkillDescParamsListIter().ToArray();
	}

	public IEnumerable<StringArray> SkillDescParamsListIter()
	{
		int length = SkillDescParamsListLength;
		for (int i = 0; i < length; i++)
		{
			StringArray? stringArray = SkillDescParamsList(i);
			if (stringArray.HasValue)
			{
				yield return stringArray.Value;
			}
		}
	}

	public string[] SkillIconList()
	{
		return SkillIconListIter().ToArray();
	}

	public IEnumerable<string> SkillIconListIter()
	{
		int length = SkillIconListLength;
		for (int i = 0; i < length; i++)
		{
			string text = SkillIconList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] SkillNameList()
	{
		return SkillNameListIter().ToArray();
	}

	public IEnumerable<string> SkillNameListIter()
	{
		int length = SkillNameListLength;
		for (int i = 0; i < length; i++)
		{
			string text = SkillNameList(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}
}
