using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHonamiStorySetFormation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActivityId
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

	public int RoleSettingLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int WeaponSettingLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PluginSettingLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHonamiStorySetFormation GetRootAsIHonamiStorySetFormation(ByteBuffer _bb)
	{
		return GetRootAsIHonamiStorySetFormation(_bb, default);
	}

	public static IHonamiStorySetFormation GetRootAsIHonamiStorySetFormation(ByteBuffer _bb, IHonamiStorySetFormation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHonamiStorySetFormation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IHonamiStoryRoleSetting? RoleSetting(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IHonamiStoryRoleSetting).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IHonamiStoryWeaponEquipSetting? WeaponSetting(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IHonamiStoryWeaponEquipSetting).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IHonamiStoryPluginEquipSetting? PluginSetting(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IHonamiStoryPluginEquipSetting).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IHonamiStorySetFormation> CreateIHonamiStorySetFormation(FlatBufferBuilder builder, int ActivityId = 0, VectorOffset RoleSettingOffset = default(VectorOffset), VectorOffset WeaponSettingOffset = default(VectorOffset), VectorOffset PluginSettingOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddPluginSetting(builder, PluginSettingOffset);
		AddWeaponSetting(builder, WeaponSettingOffset);
		AddRoleSetting(builder, RoleSettingOffset);
		AddActivityId(builder, ActivityId);
		AddNullMask(builder, NullMask);
		return EndIHonamiStorySetFormation(builder);
	}

	public static void StartIHonamiStorySetFormation(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddActivityId(FlatBufferBuilder builder, int activityId)
	{
		builder.AddInt(0, activityId, 0);
	}

	public static void AddRoleSetting(FlatBufferBuilder builder, VectorOffset roleSettingOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, roleSettingOffset.Value, 0);
	}

	public static VectorOffset CreateRoleSettingVector(FlatBufferBuilder builder, Offset<IHonamiStoryRoleSetting>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleSettingVectorBlock(FlatBufferBuilder builder, Offset<IHonamiStoryRoleSetting>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IHonamiStoryRoleSetting>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleSettingVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IHonamiStoryRoleSetting>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IHonamiStoryRoleSetting>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleSettingVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IHonamiStoryRoleSetting>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRoleSettingVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddWeaponSetting(FlatBufferBuilder builder, VectorOffset weaponSettingOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, weaponSettingOffset.Value, 0);
	}

	public static VectorOffset CreateWeaponSettingVector(FlatBufferBuilder builder, Offset<IHonamiStoryWeaponEquipSetting>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateWeaponSettingVectorBlock(FlatBufferBuilder builder, Offset<IHonamiStoryWeaponEquipSetting>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IHonamiStoryWeaponEquipSetting>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateWeaponSettingVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IHonamiStoryWeaponEquipSetting>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IHonamiStoryWeaponEquipSetting>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateWeaponSettingVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IHonamiStoryWeaponEquipSetting>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartWeaponSettingVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPluginSetting(FlatBufferBuilder builder, VectorOffset pluginSettingOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, pluginSettingOffset.Value, 0);
	}

	public static VectorOffset CreatePluginSettingVector(FlatBufferBuilder builder, Offset<IHonamiStoryPluginEquipSetting>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePluginSettingVectorBlock(FlatBufferBuilder builder, Offset<IHonamiStoryPluginEquipSetting>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IHonamiStoryPluginEquipSetting>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePluginSettingVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IHonamiStoryPluginEquipSetting>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IHonamiStoryPluginEquipSetting>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePluginSettingVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IHonamiStoryPluginEquipSetting>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPluginSettingVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IHonamiStorySetFormation> EndIHonamiStorySetFormation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHonamiStorySetFormation>(builder.EndTable());
	}

	public IHonamiStorySetFormationT UnPack()
	{
		IHonamiStorySetFormationT honamiStorySetFormationT = new IHonamiStorySetFormationT();
		UnPackTo(honamiStorySetFormationT);
		return honamiStorySetFormationT;
	}

	public void UnPackTo(IHonamiStorySetFormationT _o)
	{
		_o.ActivityId = ActivityId;
		_o.RoleSetting = new List<IHonamiStoryRoleSettingT>();
		for (int i = 0; i < RoleSettingLength; i++)
		{
			_o.RoleSetting.Add(RoleSetting(i).HasValue ? RoleSetting(i).Value.UnPack() : null);
		}
		_o.WeaponSetting = new List<IHonamiStoryWeaponEquipSettingT>();
		for (int j = 0; j < WeaponSettingLength; j++)
		{
			_o.WeaponSetting.Add(WeaponSetting(j).HasValue ? WeaponSetting(j).Value.UnPack() : null);
		}
		_o.PluginSetting = new List<IHonamiStoryPluginEquipSettingT>();
		for (int k = 0; k < PluginSettingLength; k++)
		{
			_o.PluginSetting.Add(PluginSetting(k).HasValue ? PluginSetting(k).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IHonamiStorySetFormation> Pack(FlatBufferBuilder builder, IHonamiStorySetFormationT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset roleSettingOffset = default;
		if (_o.RoleSetting != null)
		{
			Offset<IHonamiStoryRoleSetting>[] array = new Offset<IHonamiStoryRoleSetting>[_o.RoleSetting.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IHonamiStoryRoleSetting.Pack(builder, _o.RoleSetting[i]);
			}
			roleSettingOffset = CreateRoleSettingVector(builder, array);
		}
		VectorOffset weaponSettingOffset = default;
		if (_o.WeaponSetting != null)
		{
			Offset<IHonamiStoryWeaponEquipSetting>[] array2 = new Offset<IHonamiStoryWeaponEquipSetting>[_o.WeaponSetting.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IHonamiStoryWeaponEquipSetting.Pack(builder, _o.WeaponSetting[j]);
			}
			weaponSettingOffset = CreateWeaponSettingVector(builder, array2);
		}
		VectorOffset pluginSettingOffset = default;
		if (_o.PluginSetting != null)
		{
			Offset<IHonamiStoryPluginEquipSetting>[] array3 = new Offset<IHonamiStoryPluginEquipSetting>[_o.PluginSetting.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IHonamiStoryPluginEquipSetting.Pack(builder, _o.PluginSetting[k]);
			}
			pluginSettingOffset = CreatePluginSettingVector(builder, array3);
		}
		return CreateIHonamiStorySetFormation(builder, _o.ActivityId, roleSettingOffset, weaponSettingOffset, pluginSettingOffset, _o.NullMask);
	}
}
