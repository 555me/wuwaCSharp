using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueViewGroup : IMessage<RogueViewGroup>, IMessage, IEquatable<RogueViewGroup>, IDeepCloneable<RogueViewGroup>, IBufferMessage
{
	private static readonly MessageParser<RogueViewGroup> _parser = new MessageParser<RogueViewGroup>((Func<RogueViewGroup>)(() => new RogueViewGroup()));

	private UnknownFieldSet _unknownFields;

	public const int RogueViewUnitFieldNumber = 1;

	private RogueViewUnit rogueViewUnit_;

	public const int ChildRogueViewUnitsFieldNumber = 2;

	private static readonly FieldCodec<RogueViewUnit> _repeated_childRogueViewUnits_codec = FieldCodec.ForMessage<RogueViewUnit>(18u, RogueViewUnit.Parser);

	private readonly RepeatedField<RogueViewUnit> childRogueViewUnits_ = new RepeatedField<RogueViewUnit>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RogueViewGroup> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueViewUnit RogueViewUnit
	{
		get
		{
			return rogueViewUnit_;
		}
		set
		{
			rogueViewUnit_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueViewUnit> ChildRogueViewUnits => childRogueViewUnits_;

	public static RogueViewGroup Create()
	{
		return new RogueViewGroup();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueViewGroup()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueViewGroup(RogueViewGroup other)
		: this()
	{
		rogueViewUnit_ = ((other.rogueViewUnit_ != null) ? other.rogueViewUnit_.Clone() : null);
		childRogueViewUnits_ = other.childRogueViewUnits_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueViewGroup Clone()
	{
		return new RogueViewGroup(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueViewGroup);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueViewGroup other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RogueViewUnit, other.RogueViewUnit))
		{
			return false;
		}
		if (!childRogueViewUnits_.Equals(other.childRogueViewUnits_))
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
		if (rogueViewUnit_ != null)
		{
			num ^= RogueViewUnit.GetHashCode();
		}
		num ^= ((object)childRogueViewUnits_).GetHashCode();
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
		if (rogueViewUnit_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)RogueViewUnit);
		}
		childRogueViewUnits_.WriteTo(ref output, _repeated_childRogueViewUnits_codec);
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
		if (rogueViewUnit_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueViewUnit);
		}
		num += childRogueViewUnits_.CalculateSize(_repeated_childRogueViewUnits_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueViewGroup other)
	{
		if (other == null)
		{
			return;
		}
		if (other.rogueViewUnit_ != null)
		{
			if (rogueViewUnit_ == null)
			{
				RogueViewUnit = new RogueViewUnit();
			}
			RogueViewUnit.MergeFrom(other.RogueViewUnit);
		}
		childRogueViewUnits_.Add((IEnumerable<RogueViewUnit>)other.childRogueViewUnits_);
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
				if (rogueViewUnit_ == null)
				{
					RogueViewUnit = new RogueViewUnit();
				}
				input.ReadMessage((IMessage)(object)RogueViewUnit);
				break;
			case 18u:
				childRogueViewUnits_.AddEntriesFrom(ref input, _repeated_childRogueViewUnits_codec);
				break;
			}
		}
	}
}
