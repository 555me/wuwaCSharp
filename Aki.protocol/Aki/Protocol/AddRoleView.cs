using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AddRoleView : IMessage<AddRoleView>, IMessage, IEquatable<AddRoleView>, IDeepCloneable<AddRoleView>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OldRogueResRoleFieldNumber = 1;

	private RogueResRole oldRogueResRole_;

	public const int NewRogueResRoleFieldNumber = 2;

	private RogueResRole newRogueResRole_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResRole OldRogueResRole
	{
		get
		{
			return oldRogueResRole_;
		}
		set
		{
			oldRogueResRole_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResRole NewRogueResRole
	{
		get
		{
			return newRogueResRole_;
		}
		set
		{
			newRogueResRole_ = value;
		}
	}

	public static AddRoleView Create()
	{
		return new AddRoleView();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddRoleView()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddRoleView(AddRoleView other)
		: this()
	{
		oldRogueResRole_ = ((other.oldRogueResRole_ != null) ? other.oldRogueResRole_.Clone() : null);
		newRogueResRole_ = ((other.newRogueResRole_ != null) ? other.newRogueResRole_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddRoleView Clone()
	{
		return new AddRoleView(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AddRoleView);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AddRoleView other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(OldRogueResRole, other.OldRogueResRole))
		{
			return false;
		}
		if (!object.Equals(NewRogueResRole, other.NewRogueResRole))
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
		if (oldRogueResRole_ != null)
		{
			num ^= OldRogueResRole.GetHashCode();
		}
		if (newRogueResRole_ != null)
		{
			num ^= NewRogueResRole.GetHashCode();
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
		if (oldRogueResRole_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)OldRogueResRole);
		}
		if (newRogueResRole_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)NewRogueResRole);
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
		if (oldRogueResRole_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OldRogueResRole);
		}
		if (newRogueResRole_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NewRogueResRole);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AddRoleView other)
	{
		if (other == null)
		{
			return;
		}
		if (other.oldRogueResRole_ != null)
		{
			if (oldRogueResRole_ == null)
			{
				OldRogueResRole = new RogueResRole();
			}
			OldRogueResRole.MergeFrom(other.OldRogueResRole);
		}
		if (other.newRogueResRole_ != null)
		{
			if (newRogueResRole_ == null)
			{
				NewRogueResRole = new RogueResRole();
			}
			NewRogueResRole.MergeFrom(other.NewRogueResRole);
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
				if (oldRogueResRole_ == null)
				{
					OldRogueResRole = new RogueResRole();
				}
				input.ReadMessage((IMessage)(object)OldRogueResRole);
				break;
			case 18u:
				if (newRogueResRole_ == null)
				{
					NewRogueResRole = new RogueResRole();
				}
				input.ReadMessage((IMessage)(object)NewRogueResRole);
				break;
			}
		}
	}
}
