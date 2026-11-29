using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcPerformance : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EffectGroupDa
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcPerformance GetRootAsIPasserbyNpcPerformance(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcPerformance(_bb, default);
	}

	public static IPasserbyNpcPerformance GetRootAsIPasserbyNpcPerformance(ByteBuffer _bb, IPasserbyNpcPerformance obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcPerformance __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEffectGroupDaBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEffectGroupDaArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IPasserbyNpcPerformance> CreateIPasserbyNpcPerformance(FlatBufferBuilder builder, StringOffset EffectGroupDaOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddEffectGroupDa(builder, EffectGroupDaOffset);
		return EndIPasserbyNpcPerformance(builder);
	}

	public static void StartIPasserbyNpcPerformance(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddEffectGroupDa(FlatBufferBuilder builder, StringOffset effectGroupDaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, effectGroupDaOffset.Value, 0);
	}

	public static Offset<IPasserbyNpcPerformance> EndIPasserbyNpcPerformance(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcPerformance>(builder.EndTable());
	}

	public IPasserbyNpcPerformanceT UnPack()
	{
		IPasserbyNpcPerformanceT passerbyNpcPerformanceT = new IPasserbyNpcPerformanceT();
		UnPackTo(passerbyNpcPerformanceT);
		return passerbyNpcPerformanceT;
	}

	public void UnPackTo(IPasserbyNpcPerformanceT _o)
	{
		_o.EffectGroupDa = EffectGroupDa;
	}

	public static Offset<IPasserbyNpcPerformance> Pack(FlatBufferBuilder builder, IPasserbyNpcPerformanceT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset effectGroupDaOffset = ((_o.EffectGroupDa == null) ? default(StringOffset) : builder.CreateString(_o.EffectGroupDa));
		return CreateIPasserbyNpcPerformance(builder, effectGroupDaOffset);
	}
}
