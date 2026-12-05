using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueChooseData : IMessage<RoverRogueChooseData>, IMessage, IEquatable<RoverRogueChooseData>, IDeepCloneable<RoverRogueChooseData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BindIdFieldNumber = 1;

	private int bindId_;

	public const int TypeFieldNumber = 2;

	private RoverRogueGainOperateType type_;

	public const int LayerFieldNumber = 3;

	private int layer_;

	public const int IsSelectFieldNumber = 4;

	private bool isSelect_;

	public const int MaxTimeFieldNumber = 5;

	private int maxTime_;

	public const int UseTimeFieldNumber = 6;

	private int useTime_;

	public const int EntriesFieldNumber = 7;

	private static readonly FieldCodec<RoverRogueGainEntry> _repeated_entries_codec = FieldCodec.ForMessage<RoverRogueGainEntry>(58u, RoverRogueGainEntry.Parser);

	private readonly RepeatedField<RoverRogueGainEntry> entries_ = new RepeatedField<RoverRogueGainEntry>();

	public const int RefreshCostFieldNumber = 8;

	private int refreshCost_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BindId
	{
		get
		{
			return bindId_;
		}
		set
		{
			bindId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGainOperateType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Layer
	{
		get
		{
			return layer_;
		}
		set
		{
			layer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSelect
	{
		get
		{
			return isSelect_;
		}
		set
		{
			isSelect_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxTime
	{
		get
		{
			return maxTime_;
		}
		set
		{
			maxTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UseTime
	{
		get
		{
			return useTime_;
		}
		set
		{
			useTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueGainEntry> Entries => entries_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RefreshCost
	{
		get
		{
			return refreshCost_;
		}
		set
		{
			refreshCost_ = value;
		}
	}

	public static RoverRogueChooseData Create()
	{
		return new RoverRogueChooseData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueChooseData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueChooseData(RoverRogueChooseData other)
		: this()
	{
		bindId_ = other.bindId_;
		type_ = other.type_;
		layer_ = other.layer_;
		isSelect_ = other.isSelect_;
		maxTime_ = other.maxTime_;
		useTime_ = other.useTime_;
		entries_ = other.entries_.Clone();
		refreshCost_ = other.refreshCost_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueChooseData Clone()
	{
		return new RoverRogueChooseData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueChooseData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueChooseData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BindId != other.BindId)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (Layer != other.Layer)
		{
			return false;
		}
		if (IsSelect != other.IsSelect)
		{
			return false;
		}
		if (MaxTime != other.MaxTime)
		{
			return false;
		}
		if (UseTime != other.UseTime)
		{
			return false;
		}
		if (!entries_.Equals(other.entries_))
		{
			return false;
		}
		if (RefreshCost != other.RefreshCost)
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
		if (BindId != 0)
		{
			num ^= BindId.GetHashCode();
		}
		if (Type != RoverRogueGainOperateType.RoverRogueBlessSelect)
		{
			num ^= Type.GetHashCode();
		}
		if (Layer != 0)
		{
			num ^= Layer.GetHashCode();
		}
		if (IsSelect)
		{
			num ^= IsSelect.GetHashCode();
		}
		if (MaxTime != 0)
		{
			num ^= MaxTime.GetHashCode();
		}
		if (UseTime != 0)
		{
			num ^= UseTime.GetHashCode();
		}
		num ^= ((object)entries_).GetHashCode();
		if (RefreshCost != 0)
		{
			num ^= RefreshCost.GetHashCode();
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
		if (BindId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BindId);
		}
		if (Type != RoverRogueGainOperateType.RoverRogueBlessSelect)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
		}
		if (Layer != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Layer);
		}
		if (IsSelect)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsSelect);
		}
		if (MaxTime != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(MaxTime);
		}
		if (UseTime != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(UseTime);
		}
		entries_.WriteTo(ref output, _repeated_entries_codec);
		if (RefreshCost != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(RefreshCost);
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
		if (BindId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BindId);
		}
		if (Type != RoverRogueGainOperateType.RoverRogueBlessSelect)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Layer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Layer);
		}
		if (IsSelect)
		{
			num += 2;
		}
		if (MaxTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxTime);
		}
		if (UseTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseTime);
		}
		num += entries_.CalculateSize(_repeated_entries_codec);
		if (RefreshCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshCost);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueChooseData other)
	{
		if (other != null)
		{
			if (other.BindId != 0)
			{
				BindId = other.BindId;
			}
			if (other.Type != RoverRogueGainOperateType.RoverRogueBlessSelect)
			{
				Type = other.Type;
			}
			if (other.Layer != 0)
			{
				Layer = other.Layer;
			}
			if (other.IsSelect)
			{
				IsSelect = other.IsSelect;
			}
			if (other.MaxTime != 0)
			{
				MaxTime = other.MaxTime;
			}
			if (other.UseTime != 0)
			{
				UseTime = other.UseTime;
			}
			entries_.Add((IEnumerable<RoverRogueGainEntry>)other.entries_);
			if (other.RefreshCost != 0)
			{
				RefreshCost = other.RefreshCost;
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
				BindId = input.ReadInt32();
				break;
			case 16u:
				Type = (RoverRogueGainOperateType)input.ReadEnum();
				break;
			case 24u:
				Layer = input.ReadInt32();
				break;
			case 32u:
				IsSelect = input.ReadBool();
				break;
			case 40u:
				MaxTime = input.ReadInt32();
				break;
			case 48u:
				UseTime = input.ReadInt32();
				break;
			case 58u:
				entries_.AddEntriesFrom(ref input, _repeated_entries_codec);
				break;
			case 64u:
				RefreshCost = input.ReadInt32();
				break;
			}
		}
	}
}
