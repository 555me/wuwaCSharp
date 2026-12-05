using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IProjectionMachine : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ItemId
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

	public string PhotoAsset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool HideFixedPhoto
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IProjectionMachinePhotoFilter? PhotoFilter
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IProjectionMachinePhotoFilter).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IProjectionMachine GetRootAsIProjectionMachine(ByteBuffer _bb)
	{
		return GetRootAsIProjectionMachine(_bb, default);
	}

	public static IProjectionMachine GetRootAsIProjectionMachine(ByteBuffer _bb, IProjectionMachine obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProjectionMachine __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPhotoAssetBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetPhotoAssetArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IProjectionMachine> CreateIProjectionMachine(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, int ItemId = 0, StringOffset PhotoAssetOffset = default(StringOffset), bool HideFixedPhoto = false, Offset<IProjectionMachinePhotoFilter> PhotoFilterOffset = default(Offset<IProjectionMachinePhotoFilter>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddPhotoFilter(builder, PhotoFilterOffset);
		AddPhotoAsset(builder, PhotoAssetOffset);
		AddItemId(builder, ItemId);
		AddNullMask(builder, NullMask);
		AddHideFixedPhoto(builder, HideFixedPhoto);
		AddType(builder, Type);
		return EndIProjectionMachine(builder);
	}

	public static void StartIProjectionMachine(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddItemId(FlatBufferBuilder builder, int itemId)
	{
		builder.AddInt(1, itemId, 0);
	}

	public static void AddPhotoAsset(FlatBufferBuilder builder, StringOffset photoAssetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, photoAssetOffset.Value, 0);
	}

	public static void AddHideFixedPhoto(FlatBufferBuilder builder, bool hideFixedPhoto)
	{
		builder.AddBool(3, hideFixedPhoto, false);
	}

	public static void AddPhotoFilter(FlatBufferBuilder builder, Offset<IProjectionMachinePhotoFilter> photoFilterOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, photoFilterOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IProjectionMachine> EndIProjectionMachine(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProjectionMachine>(builder.EndTable());
	}

	public IProjectionMachineT UnPack()
	{
		IProjectionMachineT projectionMachineT = new IProjectionMachineT();
		UnPackTo(projectionMachineT);
		return projectionMachineT;
	}

	public void UnPackTo(IProjectionMachineT _o)
	{
		_o.Type = Type;
		_o.ItemId = ItemId;
		_o.PhotoAsset = PhotoAsset;
		_o.HideFixedPhoto = HideFixedPhoto;
		_o.PhotoFilter = (PhotoFilter.HasValue ? PhotoFilter.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IProjectionMachine> Pack(FlatBufferBuilder builder, IProjectionMachineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset photoAssetOffset = ((_o.PhotoAsset == null) ? default(StringOffset) : builder.CreateString(_o.PhotoAsset));
		Offset<IProjectionMachinePhotoFilter> photoFilterOffset = ((_o.PhotoFilter == null) ? default(Offset<IProjectionMachinePhotoFilter>) : IProjectionMachinePhotoFilter.Pack(builder, _o.PhotoFilter));
		return CreateIProjectionMachine(builder, _o.Type, _o.ItemId, photoAssetOffset, _o.HideFixedPhoto, photoFilterOffset, _o.NullMask);
	}
}
