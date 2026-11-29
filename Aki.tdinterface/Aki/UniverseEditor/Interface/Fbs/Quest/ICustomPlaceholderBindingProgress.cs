using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICustomPlaceholderBindingProgress : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string PlaceHolderName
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

	public IPlayerHavingItemCount? BindingProgressType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayerHavingItemCount).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICustomPlaceholderBindingProgress GetRootAsICustomPlaceholderBindingProgress(ByteBuffer _bb)
	{
		return GetRootAsICustomPlaceholderBindingProgress(_bb, default);
	}

	public static ICustomPlaceholderBindingProgress GetRootAsICustomPlaceholderBindingProgress(ByteBuffer _bb, ICustomPlaceholderBindingProgress obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomPlaceholderBindingProgress __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPlaceHolderNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetPlaceHolderNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ICustomPlaceholderBindingProgress> CreateICustomPlaceholderBindingProgress(FlatBufferBuilder builder, StringOffset PlaceHolderNameOffset = default(StringOffset), Offset<IPlayerHavingItemCount> BindingProgressTypeOffset = default(Offset<IPlayerHavingItemCount>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBindingProgressType(builder, BindingProgressTypeOffset);
		AddPlaceHolderName(builder, PlaceHolderNameOffset);
		return EndICustomPlaceholderBindingProgress(builder);
	}

	public static void StartICustomPlaceholderBindingProgress(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPlaceHolderName(FlatBufferBuilder builder, StringOffset placeHolderNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, placeHolderNameOffset.Value, 0);
	}

	public static void AddBindingProgressType(FlatBufferBuilder builder, Offset<IPlayerHavingItemCount> bindingProgressTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, bindingProgressTypeOffset.Value, 0);
	}

	public static Offset<ICustomPlaceholderBindingProgress> EndICustomPlaceholderBindingProgress(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomPlaceholderBindingProgress>(builder.EndTable());
	}

	public ICustomPlaceholderBindingProgressT UnPack()
	{
		ICustomPlaceholderBindingProgressT customPlaceholderBindingProgressT = new ICustomPlaceholderBindingProgressT();
		UnPackTo(customPlaceholderBindingProgressT);
		return customPlaceholderBindingProgressT;
	}

	public void UnPackTo(ICustomPlaceholderBindingProgressT _o)
	{
		_o.PlaceHolderName = PlaceHolderName;
		_o.BindingProgressType = (BindingProgressType.HasValue ? BindingProgressType.Value.UnPack() : null);
	}

	public static Offset<ICustomPlaceholderBindingProgress> Pack(FlatBufferBuilder builder, ICustomPlaceholderBindingProgressT _o)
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
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset placeHolderNameOffset = ((_o.PlaceHolderName == null) ? default(StringOffset) : builder.CreateString(_o.PlaceHolderName));
		Offset<IPlayerHavingItemCount> bindingProgressTypeOffset = ((_o.BindingProgressType == null) ? default(Offset<IPlayerHavingItemCount>) : IPlayerHavingItemCount.Pack(builder, _o.BindingProgressType));
		return CreateICustomPlaceholderBindingProgress(builder, placeHolderNameOffset, bindingProgressTypeOffset);
	}
}
