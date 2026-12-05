using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExtraAiAlert : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MoveAlert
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

	public int StopAlert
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

	public int SelfStateAlertLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IExtraAiAlert GetRootAsIExtraAiAlert(ByteBuffer _bb)
	{
		return GetRootAsIExtraAiAlert(_bb, default);
	}

	public static IExtraAiAlert GetRootAsIExtraAiAlert(ByteBuffer _bb, IExtraAiAlert obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExtraAiAlert __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IStateAlert? SelfStateAlert(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IStateAlert).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IExtraAiAlert> CreateIExtraAiAlert(FlatBufferBuilder builder, int MoveAlert = 0, int StopAlert = 0, VectorOffset SelfStateAlertOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSelfStateAlert(builder, SelfStateAlertOffset);
		AddStopAlert(builder, StopAlert);
		AddMoveAlert(builder, MoveAlert);
		AddNullMask(builder, NullMask);
		return EndIExtraAiAlert(builder);
	}

	public static void StartIExtraAiAlert(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddMoveAlert(FlatBufferBuilder builder, int moveAlert)
	{
		builder.AddInt(0, moveAlert, 0);
	}

	public static void AddStopAlert(FlatBufferBuilder builder, int stopAlert)
	{
		builder.AddInt(1, stopAlert, 0);
	}

	public static void AddSelfStateAlert(FlatBufferBuilder builder, VectorOffset selfStateAlertOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, selfStateAlertOffset.Value, 0);
	}

	public static VectorOffset CreateSelfStateAlertVector(FlatBufferBuilder builder, Offset<IStateAlert>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSelfStateAlertVectorBlock(FlatBufferBuilder builder, Offset<IStateAlert>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IStateAlert>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSelfStateAlertVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IStateAlert>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IStateAlert>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSelfStateAlertVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IStateAlert>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSelfStateAlertVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IExtraAiAlert> EndIExtraAiAlert(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExtraAiAlert>(builder.EndTable());
	}

	public IExtraAiAlertT UnPack()
	{
		IExtraAiAlertT extraAiAlertT = new IExtraAiAlertT();
		UnPackTo(extraAiAlertT);
		return extraAiAlertT;
	}

	public void UnPackTo(IExtraAiAlertT _o)
	{
		_o.MoveAlert = MoveAlert;
		_o.StopAlert = StopAlert;
		_o.SelfStateAlert = new List<IStateAlertT>();
		for (int i = 0; i < SelfStateAlertLength; i++)
		{
			_o.SelfStateAlert.Add(SelfStateAlert(i).HasValue ? SelfStateAlert(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IExtraAiAlert> Pack(FlatBufferBuilder builder, IExtraAiAlertT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset selfStateAlertOffset = default;
		if (_o.SelfStateAlert != null)
		{
			Offset<IStateAlert>[] array = new Offset<IStateAlert>[_o.SelfStateAlert.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IStateAlert.Pack(builder, _o.SelfStateAlert[i]);
			}
			selfStateAlertOffset = CreateSelfStateAlertVector(builder, array);
		}
		return CreateIExtraAiAlert(builder, _o.MoveAlert, _o.StopAlert, selfStateAlertOffset, _o.NullMask);
	}
}
