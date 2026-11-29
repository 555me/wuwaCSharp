using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefenseComponentPb : IMessage<TrapDefenseComponentPb>, IMessage, IEquatable<TrapDefenseComponentPb>, IDeepCloneable<TrapDefenseComponentPb>, IBufferMessage
{
	public enum DataOneofCase
	{
		None,
		BuildingPbData,
		AuxiliaryPbData,
		MonsterPbData,
		GoldenCoinPbData,
		SpecialCellPbData
	}

	private UnknownFieldSet _unknownFields;

	public const int BuildingPbDataFieldNumber = 1;

	public const int AuxiliaryPbDataFieldNumber = 2;

	public const int MonsterPbDataFieldNumber = 3;

	public const int GoldenCoinPbDataFieldNumber = 4;

	public const int SpecialCellPbDataFieldNumber = 5;

	private object data_;

	private DataOneofCase dataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseBuildingPbData BuildingPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.BuildingPbData)
			{
				return null;
			}
			return (TrapDefenseBuildingPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.BuildingPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseAuxiliaryPbData AuxiliaryPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.AuxiliaryPbData)
			{
				return null;
			}
			return (TrapDefenseAuxiliaryPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.AuxiliaryPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseMonsterPbData MonsterPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.MonsterPbData)
			{
				return null;
			}
			return (TrapDefenseMonsterPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.MonsterPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseGoldenCoinPbData GoldenCoinPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.GoldenCoinPbData)
			{
				return null;
			}
			return (TrapDefenseGoldenCoinPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.GoldenCoinPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseSpecialCellPbData SpecialCellPbData
	{
		get
		{
			if (dataCase_ != DataOneofCase.SpecialCellPbData)
			{
				return null;
			}
			return (TrapDefenseSpecialCellPbData)data_;
		}
		set
		{
			data_ = value;
			dataCase_ = ((value != null) ? DataOneofCase.SpecialCellPbData : DataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DataOneofCase DataCase => dataCase_;

	public static TrapDefenseComponentPb Create()
	{
		return new TrapDefenseComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseComponentPb(TrapDefenseComponentPb other)
		: this()
	{
		switch (other.DataCase)
		{
		case DataOneofCase.BuildingPbData:
			BuildingPbData = other.BuildingPbData.Clone();
			break;
		case DataOneofCase.AuxiliaryPbData:
			AuxiliaryPbData = other.AuxiliaryPbData.Clone();
			break;
		case DataOneofCase.MonsterPbData:
			MonsterPbData = other.MonsterPbData.Clone();
			break;
		case DataOneofCase.GoldenCoinPbData:
			GoldenCoinPbData = other.GoldenCoinPbData.Clone();
			break;
		case DataOneofCase.SpecialCellPbData:
			SpecialCellPbData = other.SpecialCellPbData.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseComponentPb Clone()
	{
		return new TrapDefenseComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearData()
	{
		dataCase_ = DataOneofCase.None;
		data_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(BuildingPbData, other.BuildingPbData))
		{
			return false;
		}
		if (!object.Equals(AuxiliaryPbData, other.AuxiliaryPbData))
		{
			return false;
		}
		if (!object.Equals(MonsterPbData, other.MonsterPbData))
		{
			return false;
		}
		if (!object.Equals(GoldenCoinPbData, other.GoldenCoinPbData))
		{
			return false;
		}
		if (!object.Equals(SpecialCellPbData, other.SpecialCellPbData))
		{
			return false;
		}
		if (DataCase != other.DataCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (dataCase_ == DataOneofCase.BuildingPbData)
		{
			num ^= BuildingPbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.AuxiliaryPbData)
		{
			num ^= AuxiliaryPbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.MonsterPbData)
		{
			num ^= MonsterPbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.GoldenCoinPbData)
		{
			num ^= GoldenCoinPbData.GetHashCode();
		}
		if (dataCase_ == DataOneofCase.SpecialCellPbData)
		{
			num ^= SpecialCellPbData.GetHashCode();
		}
		num ^= (int)dataCase_;
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (dataCase_ == DataOneofCase.BuildingPbData)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)BuildingPbData);
		}
		if (dataCase_ == DataOneofCase.AuxiliaryPbData)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)AuxiliaryPbData);
		}
		if (dataCase_ == DataOneofCase.MonsterPbData)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)MonsterPbData);
		}
		if (dataCase_ == DataOneofCase.GoldenCoinPbData)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)GoldenCoinPbData);
		}
		if (dataCase_ == DataOneofCase.SpecialCellPbData)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)SpecialCellPbData);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (dataCase_ == DataOneofCase.BuildingPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BuildingPbData);
		}
		if (dataCase_ == DataOneofCase.AuxiliaryPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AuxiliaryPbData);
		}
		if (dataCase_ == DataOneofCase.MonsterPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MonsterPbData);
		}
		if (dataCase_ == DataOneofCase.GoldenCoinPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GoldenCoinPbData);
		}
		if (dataCase_ == DataOneofCase.SpecialCellPbData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SpecialCellPbData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseComponentPb other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.DataCase)
		{
		case DataOneofCase.BuildingPbData:
			if (BuildingPbData == null)
			{
				BuildingPbData = new TrapDefenseBuildingPbData();
			}
			BuildingPbData.MergeFrom(other.BuildingPbData);
			break;
		case DataOneofCase.AuxiliaryPbData:
			if (AuxiliaryPbData == null)
			{
				AuxiliaryPbData = new TrapDefenseAuxiliaryPbData();
			}
			AuxiliaryPbData.MergeFrom(other.AuxiliaryPbData);
			break;
		case DataOneofCase.MonsterPbData:
			if (MonsterPbData == null)
			{
				MonsterPbData = new TrapDefenseMonsterPbData();
			}
			MonsterPbData.MergeFrom(other.MonsterPbData);
			break;
		case DataOneofCase.GoldenCoinPbData:
			if (GoldenCoinPbData == null)
			{
				GoldenCoinPbData = new TrapDefenseGoldenCoinPbData();
			}
			GoldenCoinPbData.MergeFrom(other.GoldenCoinPbData);
			break;
		case DataOneofCase.SpecialCellPbData:
			if (SpecialCellPbData == null)
			{
				SpecialCellPbData = new TrapDefenseSpecialCellPbData();
			}
			SpecialCellPbData.MergeFrom(other.SpecialCellPbData);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
			{
				TrapDefenseBuildingPbData trapDefenseBuildingPbData = new TrapDefenseBuildingPbData();
				if (dataCase_ == DataOneofCase.BuildingPbData)
				{
					trapDefenseBuildingPbData.MergeFrom(BuildingPbData);
				}
				input.ReadMessage((IMessage)(object)trapDefenseBuildingPbData);
				BuildingPbData = trapDefenseBuildingPbData;
				break;
			}
			case 18u:
			{
				TrapDefenseAuxiliaryPbData trapDefenseAuxiliaryPbData = new TrapDefenseAuxiliaryPbData();
				if (dataCase_ == DataOneofCase.AuxiliaryPbData)
				{
					trapDefenseAuxiliaryPbData.MergeFrom(AuxiliaryPbData);
				}
				input.ReadMessage((IMessage)(object)trapDefenseAuxiliaryPbData);
				AuxiliaryPbData = trapDefenseAuxiliaryPbData;
				break;
			}
			case 26u:
			{
				TrapDefenseMonsterPbData trapDefenseMonsterPbData = new TrapDefenseMonsterPbData();
				if (dataCase_ == DataOneofCase.MonsterPbData)
				{
					trapDefenseMonsterPbData.MergeFrom(MonsterPbData);
				}
				input.ReadMessage((IMessage)(object)trapDefenseMonsterPbData);
				MonsterPbData = trapDefenseMonsterPbData;
				break;
			}
			case 34u:
			{
				TrapDefenseGoldenCoinPbData trapDefenseGoldenCoinPbData = new TrapDefenseGoldenCoinPbData();
				if (dataCase_ == DataOneofCase.GoldenCoinPbData)
				{
					trapDefenseGoldenCoinPbData.MergeFrom(GoldenCoinPbData);
				}
				input.ReadMessage((IMessage)(object)trapDefenseGoldenCoinPbData);
				GoldenCoinPbData = trapDefenseGoldenCoinPbData;
				break;
			}
			case 42u:
			{
				TrapDefenseSpecialCellPbData trapDefenseSpecialCellPbData = new TrapDefenseSpecialCellPbData();
				if (dataCase_ == DataOneofCase.SpecialCellPbData)
				{
					trapDefenseSpecialCellPbData.MergeFrom(SpecialCellPbData);
				}
				input.ReadMessage((IMessage)(object)trapDefenseSpecialCellPbData);
				SpecialCellPbData = trapDefenseSpecialCellPbData;
				break;
			}
			}
		}
	}
}
