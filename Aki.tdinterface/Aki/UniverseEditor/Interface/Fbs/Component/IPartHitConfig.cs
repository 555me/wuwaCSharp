using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPartHitConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string PartName
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public THitBulletType HitBulletsType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return THitBulletType.NONE;
			}
			return (THitBulletType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ActionsLength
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

	public static IPartHitConfig GetRootAsIPartHitConfig(ByteBuffer _bb)
	{
		return GetRootAsIPartHitConfig(_bb, default);
	}

	public static IPartHitConfig GetRootAsIPartHitConfig(ByteBuffer _bb, IPartHitConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPartHitConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPartNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetPartNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? HitBullets<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHitBulletTypeAllCharacterAttack HitBulletsAsIHitBulletTypeAllCharacterAttack()
	{
		return this.HitBullets<IHitBulletTypeAllCharacterAttack>().Value;
	}

	public IHitBulletTypeCrystalAttack HitBulletsAsIHitBulletTypeCrystalAttack()
	{
		return this.HitBullets<IHitBulletTypeCrystalAttack>().Value;
	}

	public IHitBulletTypeFixedBulletId HitBulletsAsIHitBulletTypeFixedBulletId()
	{
		return this.HitBullets<IHitBulletTypeFixedBulletId>().Value;
	}

	public IHitBulletTypeOnlyDropAttack HitBulletsAsIHitBulletTypeOnlyDropAttack()
	{
		return this.HitBullets<IHitBulletTypeOnlyDropAttack>().Value;
	}

	public IHitBulletTypePlayerAttack HitBulletsAsIHitBulletTypePlayerAttack()
	{
		return this.HitBullets<IHitBulletTypePlayerAttack>().Value;
	}

	public IHitBulletTypePlayerOrThrenodianAttack HitBulletsAsIHitBulletTypePlayerOrThrenodianAttack()
	{
		return this.HitBullets<IHitBulletTypePlayerOrThrenodianAttack>().Value;
	}

	public IActionInfo? Actions(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPartHitConfig> CreateIPartHitConfig(FlatBufferBuilder builder, StringOffset PartNameOffset = default(StringOffset), THitBulletType HitBullets_type = THitBulletType.NONE, int HitBulletsOffset = 0, VectorOffset ActionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddActions(builder, ActionsOffset);
		AddHitBullets(builder, HitBulletsOffset);
		AddPartName(builder, PartNameOffset);
		AddNullMask(builder, NullMask);
		AddHitBulletsType(builder, HitBullets_type);
		return EndIPartHitConfig(builder);
	}

	public static void StartIPartHitConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddPartName(FlatBufferBuilder builder, StringOffset partNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, partNameOffset.Value, 0);
	}

	public static void AddHitBulletsType(FlatBufferBuilder builder, THitBulletType hitBulletsType)
	{
		builder.AddByte(1, (byte)hitBulletsType, (byte)0);
	}

	public static void AddHitBullets(FlatBufferBuilder builder, int hitBulletsOffset)
	{
		builder.AddOffset(2, hitBulletsOffset, 0);
	}

	public static void AddActions(FlatBufferBuilder builder, VectorOffset actionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, actionsOffset.Value, 0);
	}

	public static VectorOffset CreateActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPartHitConfig> EndIPartHitConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPartHitConfig>(builder.EndTable());
	}

	public IPartHitConfigT UnPack()
	{
		IPartHitConfigT partHitConfigT = new IPartHitConfigT();
		UnPackTo(partHitConfigT);
		return partHitConfigT;
	}

	public void UnPackTo(IPartHitConfigT _o)
	{
		_o.PartName = PartName;
		_o.HitBullets = new THitBulletTypeUnion();
		_o.HitBullets.Type = HitBulletsType;
		switch (HitBulletsType)
		{
		case THitBulletType.IHitBulletTypeAllCharacterAttack:
			_o.HitBullets.Value = (this.HitBullets<IHitBulletTypeAllCharacterAttack>().HasValue ? this.HitBullets<IHitBulletTypeAllCharacterAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypeCrystalAttack:
			_o.HitBullets.Value = (this.HitBullets<IHitBulletTypeCrystalAttack>().HasValue ? this.HitBullets<IHitBulletTypeCrystalAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypeFixedBulletId:
			_o.HitBullets.Value = (this.HitBullets<IHitBulletTypeFixedBulletId>().HasValue ? this.HitBullets<IHitBulletTypeFixedBulletId>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypeOnlyDropAttack:
			_o.HitBullets.Value = (this.HitBullets<IHitBulletTypeOnlyDropAttack>().HasValue ? this.HitBullets<IHitBulletTypeOnlyDropAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypePlayerAttack:
			_o.HitBullets.Value = (this.HitBullets<IHitBulletTypePlayerAttack>().HasValue ? this.HitBullets<IHitBulletTypePlayerAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypePlayerOrThrenodianAttack:
			_o.HitBullets.Value = (this.HitBullets<IHitBulletTypePlayerOrThrenodianAttack>().HasValue ? this.HitBullets<IHitBulletTypePlayerOrThrenodianAttack>().Value.UnPack() : null);
			break;
		}
		_o.Actions = new List<IActionInfoT>();
		for (int i = 0; i < ActionsLength; i++)
		{
			_o.Actions.Add(Actions(i).HasValue ? Actions(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IPartHitConfig> Pack(FlatBufferBuilder builder, IPartHitConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset partNameOffset = ((_o.PartName == null) ? default(StringOffset) : builder.CreateString(_o.PartName));
		THitBulletType hitBullets_type = ((_o.HitBullets != null) ? _o.HitBullets.Type : THitBulletType.NONE);
		int hitBulletsOffset = ((_o.HitBullets != null) ? THitBulletTypeUnion.Pack(builder, _o.HitBullets) : 0);
		VectorOffset actionsOffset = default;
		if (_o.Actions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.Actions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.Actions[i]);
			}
			actionsOffset = CreateActionsVector(builder, array);
		}
		return CreateIPartHitConfig(builder, partNameOffset, hitBullets_type, hitBulletsOffset, actionsOffset, _o.NullMask);
	}
}
