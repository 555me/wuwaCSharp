using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefenseBuildingPbData : IMessage<TrapDefenseBuildingPbData>, IMessage, IEquatable<TrapDefenseBuildingPbData>, IDeepCloneable<TrapDefenseBuildingPbData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int configId_;

	public const int BattleLevelFieldNumber = 2;

	private int battleLevel_;

	public const int ConstructCostFieldNumber = 3;

	private int constructCost_;

	public const int DeconstructReturnFieldNumber = 4;

	private int deconstructReturn_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BattleLevel
	{
		get
		{
			return battleLevel_;
		}
		set
		{
			battleLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConstructCost
	{
		get
		{
			return constructCost_;
		}
		set
		{
			constructCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DeconstructReturn
	{
		get
		{
			return deconstructReturn_;
		}
		set
		{
			deconstructReturn_ = value;
		}
	}

	public static TrapDefenseBuildingPbData Create()
	{
		return new TrapDefenseBuildingPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseBuildingPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseBuildingPbData(TrapDefenseBuildingPbData other)
		: this()
	{
		configId_ = other.configId_;
		battleLevel_ = other.battleLevel_;
		constructCost_ = other.constructCost_;
		deconstructReturn_ = other.deconstructReturn_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseBuildingPbData Clone()
	{
		return new TrapDefenseBuildingPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseBuildingPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseBuildingPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (BattleLevel != other.BattleLevel)
		{
			return false;
		}
		if (ConstructCost != other.ConstructCost)
		{
			return false;
		}
		if (DeconstructReturn != other.DeconstructReturn)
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
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (BattleLevel != 0)
		{
			num ^= BattleLevel.GetHashCode();
		}
		if (ConstructCost != 0)
		{
			num ^= ConstructCost.GetHashCode();
		}
		if (DeconstructReturn != 0)
		{
			num ^= DeconstructReturn.GetHashCode();
		}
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
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConfigId);
		}
		if (BattleLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(BattleLevel);
		}
		if (ConstructCost != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ConstructCost);
		}
		if (DeconstructReturn != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(DeconstructReturn);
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
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (BattleLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleLevel);
		}
		if (ConstructCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConstructCost);
		}
		if (DeconstructReturn != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeconstructReturn);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseBuildingPbData other)
	{
		if (other != null)
		{
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
			}
			if (other.BattleLevel != 0)
			{
				BattleLevel = other.BattleLevel;
			}
			if (other.ConstructCost != 0)
			{
				ConstructCost = other.ConstructCost;
			}
			if (other.DeconstructReturn != 0)
			{
				DeconstructReturn = other.DeconstructReturn;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 8u:
				ConfigId = input.ReadInt32();
				break;
			case 16u:
				BattleLevel = input.ReadInt32();
				break;
			case 24u:
				ConstructCost = input.ReadInt32();
				break;
			case 32u:
				DeconstructReturn = input.ReadInt32();
				break;
			}
		}
	}
}
