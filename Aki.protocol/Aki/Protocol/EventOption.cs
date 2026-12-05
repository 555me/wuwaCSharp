using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EventOption : IMessage<EventOption>, IMessage, IEquatable<EventOption>, IDeepCloneable<EventOption>, IBufferMessage
{
	private static readonly MessageParser<EventOption> _parser = new MessageParser<EventOption>((Func<EventOption>)(() => new EventOption()));

	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int configId_;

	public const int MustSelectFieldNumber = 2;

	private bool mustSelect_;

	public const int CondInfoFieldNumber = 3;

	private CondInfo condInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EventOption> Parser => _parser;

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
	public bool MustSelect
	{
		get
		{
			return mustSelect_;
		}
		set
		{
			mustSelect_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CondInfo CondInfo
	{
		get
		{
			return condInfo_;
		}
		set
		{
			condInfo_ = value;
		}
	}

	public static EventOption Create()
	{
		return new EventOption();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EventOption()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EventOption(EventOption other)
		: this()
	{
		configId_ = other.configId_;
		mustSelect_ = other.mustSelect_;
		condInfo_ = ((other.condInfo_ != null) ? other.condInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EventOption Clone()
	{
		return new EventOption(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EventOption);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EventOption other)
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
		if (MustSelect != other.MustSelect)
		{
			return false;
		}
		if (!object.Equals(CondInfo, other.CondInfo))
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
		if (MustSelect)
		{
			num ^= MustSelect.GetHashCode();
		}
		if (condInfo_ != null)
		{
			num ^= CondInfo.GetHashCode();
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
		if (MustSelect)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(MustSelect);
		}
		if (condInfo_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)CondInfo);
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
		if (MustSelect)
		{
			num += 2;
		}
		if (condInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CondInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EventOption other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ConfigId != 0)
		{
			ConfigId = other.ConfigId;
		}
		if (other.MustSelect)
		{
			MustSelect = other.MustSelect;
		}
		if (other.condInfo_ != null)
		{
			if (condInfo_ == null)
			{
				CondInfo = new CondInfo();
			}
			CondInfo.MergeFrom(other.CondInfo);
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
			case 8u:
				ConfigId = input.ReadInt32();
				break;
			case 16u:
				MustSelect = input.ReadBool();
				break;
			case 26u:
				if (condInfo_ == null)
				{
					CondInfo = new CondInfo();
				}
				input.ReadMessage((IMessage)(object)CondInfo);
				break;
			}
		}
	}
}
