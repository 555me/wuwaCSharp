using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PinballRankData : IMessage<PinballRankData>, IMessage, IEquatable<PinballRankData>, IDeepCloneable<PinballRankData>, IBufferMessage
{
	private static readonly MessageParser<PinballRankData> _parser = new MessageParser<PinballRankData>((Func<PinballRankData>)(() => new PinballRankData()));

	private UnknownFieldSet _unknownFields;

	public const int NameFieldNumber = 1;

	private string name_ = "";

	public const int TowerLevelFieldNumber = 2;

	private int towerLevel_;

	public const int CostTimeFieldNumber = 3;

	private int costTime_;

	public const int FormationFieldNumber = 4;

	private static readonly FieldCodec<PinballRoleData> _repeated_formation_codec = FieldCodec.ForMessage<PinballRoleData>(34u, PinballRoleData.Parser);

	private readonly RepeatedField<PinballRoleData> formation_ = new RepeatedField<PinballRoleData>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PinballRankData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TowerLevel
	{
		get
		{
			return towerLevel_;
		}
		set
		{
			towerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CostTime
	{
		get
		{
			return costTime_;
		}
		set
		{
			costTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PinballRoleData> Formation => formation_;

	public static PinballRankData Create()
	{
		return new PinballRankData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballRankData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballRankData(PinballRankData other)
		: this()
	{
		name_ = other.name_;
		towerLevel_ = other.towerLevel_;
		costTime_ = other.costTime_;
		formation_ = other.formation_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballRankData Clone()
	{
		return new PinballRankData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballRankData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballRankData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (TowerLevel != other.TowerLevel)
		{
			return false;
		}
		if (CostTime != other.CostTime)
		{
			return false;
		}
		if (!formation_.Equals(other.formation_))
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (TowerLevel != 0)
		{
			num ^= TowerLevel.GetHashCode();
		}
		if (CostTime != 0)
		{
			num ^= CostTime.GetHashCode();
		}
		num ^= ((object)formation_).GetHashCode();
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
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(Name);
		}
		if (TowerLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TowerLevel);
		}
		if (CostTime != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CostTime);
		}
		formation_.WriteTo(ref output, _repeated_formation_codec);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (TowerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerLevel);
		}
		if (CostTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostTime);
		}
		num += formation_.CalculateSize(_repeated_formation_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballRankData other)
	{
		if (other != null)
		{
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			if (other.TowerLevel != 0)
			{
				TowerLevel = other.TowerLevel;
			}
			if (other.CostTime != 0)
			{
				CostTime = other.CostTime;
			}
			formation_.Add((IEnumerable<PinballRoleData>)other.formation_);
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
			case 10u:
				Name = input.ReadString();
				break;
			case 16u:
				TowerLevel = input.ReadInt32();
				break;
			case 24u:
				CostTime = input.ReadInt32();
				break;
			case 34u:
				formation_.AddEntriesFrom(ref input, _repeated_formation_codec);
				break;
			}
		}
	}
}
