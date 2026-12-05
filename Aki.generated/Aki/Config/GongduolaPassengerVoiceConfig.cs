using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct GongduolaPassengerVoiceConfig : IFlatbufferObject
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

	public string VehicleType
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

	public int TriggerType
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

	public int Priority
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

	public int TriggerWeatherIdsLength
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

	public int TriggerTimePeriodLength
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

	public int ConditionParamLength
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

	public int PlotFlowLength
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

	public string Voice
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static GongduolaPassengerVoiceConfig GetRootAsGongduolaPassengerVoiceConfig(ByteBuffer _bb)
	{
		return GetRootAsGongduolaPassengerVoiceConfig(_bb, default);
	}

	public static GongduolaPassengerVoiceConfig GetRootAsGongduolaPassengerVoiceConfig(ByteBuffer _bb, GongduolaPassengerVoiceConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public GongduolaPassengerVoiceConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetVehicleTypeBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetVehicleTypeArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public int TriggerWeatherIds(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTriggerWeatherIdsBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetTriggerWeatherIdsArray()
	{
		return __p.__vector_as_array<int>(14) ?? Array.Empty<int>();
	}

	public string TriggerTimePeriod(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public float ConditionParam(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetConditionParamBytes()
	{
		return __p.__vector_as_span<float>(18, 4);
	}

	public float[] GetConditionParamArray()
	{
		return __p.__vector_as_array<float>(18) ?? Array.Empty<float>();
	}

	public string PlotFlow(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetVoiceBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetVoiceArray()
	{
		return __p.__vector_as_array<byte>(22) ?? Array.Empty<byte>();
	}

	public float[] ConditionParam()
	{
		return GetConditionParamArray();
	}

	public IEnumerable<float> ConditionParamIter()
	{
		int length = ConditionParamLength;
		for (int i = 0; i < length; i++)
		{
			yield return ConditionParam(i);
		}
	}

	public string[] PlotFlow()
	{
		return PlotFlowIter().ToArray();
	}

	public IEnumerable<string> PlotFlowIter()
	{
		int length = PlotFlowLength;
		for (int i = 0; i < length; i++)
		{
			string text = PlotFlow(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public string[] TriggerTimePeriod()
	{
		return TriggerTimePeriodIter().ToArray();
	}

	public IEnumerable<string> TriggerTimePeriodIter()
	{
		int length = TriggerTimePeriodLength;
		for (int i = 0; i < length; i++)
		{
			string text = TriggerTimePeriod(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] TriggerWeatherIds()
	{
		return GetTriggerWeatherIdsArray();
	}

	public IEnumerable<int> TriggerWeatherIdsIter()
	{
		int length = TriggerWeatherIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return TriggerWeatherIds(i);
		}
	}
}
