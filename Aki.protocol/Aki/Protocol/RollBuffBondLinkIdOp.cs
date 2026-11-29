using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RollBuffBondLinkIdOp : IMessage<RollBuffBondLinkIdOp>, IMessage, IEquatable<RollBuffBondLinkIdOp>, IDeepCloneable<RollBuffBondLinkIdOp>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RogueResOptionFieldNumber = 1;

	private RogueResOption rogueResOption_;

	public const int RoleBondInfoViewFieldNumber = 2;

	private RoleBondInfoView roleBondInfoView_;

	public const int LinkIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_linkId_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> linkId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResOption RogueResOption
	{
		get
		{
			return rogueResOption_;
		}
		set
		{
			rogueResOption_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleBondInfoView RoleBondInfoView
	{
		get
		{
			return roleBondInfoView_;
		}
		set
		{
			roleBondInfoView_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LinkId => linkId_;

	public static RollBuffBondLinkIdOp Create()
	{
		return new RollBuffBondLinkIdOp();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBuffBondLinkIdOp()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBuffBondLinkIdOp(RollBuffBondLinkIdOp other)
		: this()
	{
		rogueResOption_ = ((other.rogueResOption_ != null) ? other.rogueResOption_.Clone() : null);
		roleBondInfoView_ = ((other.roleBondInfoView_ != null) ? other.roleBondInfoView_.Clone() : null);
		linkId_ = other.linkId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBuffBondLinkIdOp Clone()
	{
		return new RollBuffBondLinkIdOp(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RollBuffBondLinkIdOp);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RollBuffBondLinkIdOp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RogueResOption, other.RogueResOption))
		{
			return false;
		}
		if (!object.Equals(RoleBondInfoView, other.RoleBondInfoView))
		{
			return false;
		}
		if (!linkId_.Equals(other.linkId_))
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
		if (rogueResOption_ != null)
		{
			num ^= RogueResOption.GetHashCode();
		}
		if (roleBondInfoView_ != null)
		{
			num ^= RoleBondInfoView.GetHashCode();
		}
		num ^= ((object)linkId_).GetHashCode();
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
		if (rogueResOption_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)RogueResOption);
		}
		if (roleBondInfoView_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)RoleBondInfoView);
		}
		linkId_.WriteTo(ref output, _repeated_linkId_codec);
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
		if (rogueResOption_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResOption);
		}
		if (roleBondInfoView_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleBondInfoView);
		}
		num += linkId_.CalculateSize(_repeated_linkId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RollBuffBondLinkIdOp other)
	{
		if (other == null)
		{
			return;
		}
		if (other.rogueResOption_ != null)
		{
			if (rogueResOption_ == null)
			{
				RogueResOption = new RogueResOption();
			}
			RogueResOption.MergeFrom(other.RogueResOption);
		}
		if (other.roleBondInfoView_ != null)
		{
			if (roleBondInfoView_ == null)
			{
				RoleBondInfoView = new RoleBondInfoView();
			}
			RoleBondInfoView.MergeFrom(other.RoleBondInfoView);
		}
		linkId_.Add((IEnumerable<int>)other.linkId_);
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
				if (rogueResOption_ == null)
				{
					RogueResOption = new RogueResOption();
				}
				input.ReadMessage((IMessage)(object)RogueResOption);
				break;
			case 18u:
				if (roleBondInfoView_ == null)
				{
					RoleBondInfoView = new RoleBondInfoView();
				}
				input.ReadMessage((IMessage)(object)RoleBondInfoView);
				break;
			case 24u:
			case 26u:
				linkId_.AddEntriesFrom(ref input, _repeated_linkId_codec);
				break;
			}
		}
	}
}
