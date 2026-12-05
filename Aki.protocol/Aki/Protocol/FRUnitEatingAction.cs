using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FRUnitEatingAction : IMessage<FRUnitEatingAction>, IMessage, IEquatable<FRUnitEatingAction>, IDeepCloneable<FRUnitEatingAction>, IBufferMessage
{
	private static readonly MessageParser<FRUnitEatingAction> _parser = new MessageParser<FRUnitEatingAction>((Func<FRUnitEatingAction>)(() => new FRUnitEatingAction()));

	private UnknownFieldSet _unknownFields;

	public const int TargetUnitIncIdFieldNumber = 1;

	private int targetUnitIncId_;

	public const int ResourcesChangeFieldNumber = 2;

	private FRUnitResourcesChangeAction resourcesChange_;

	public const int ActionsFieldNumber = 3;

	private static readonly FieldCodec<FloroRanchUnitActionMsg> _repeated_actions_codec = FieldCodec.ForMessage<FloroRanchUnitActionMsg>(26u, FloroRanchUnitActionMsg.Parser);

	private readonly RepeatedField<FloroRanchUnitActionMsg> actions_ = new RepeatedField<FloroRanchUnitActionMsg>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FRUnitEatingAction> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetUnitIncId
	{
		get
		{
			return targetUnitIncId_;
		}
		set
		{
			targetUnitIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitResourcesChangeAction ResourcesChange
	{
		get
		{
			return resourcesChange_;
		}
		set
		{
			resourcesChange_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroRanchUnitActionMsg> Actions => actions_;

	public static FRUnitEatingAction Create()
	{
		return new FRUnitEatingAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitEatingAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitEatingAction(FRUnitEatingAction other)
		: this()
	{
		targetUnitIncId_ = other.targetUnitIncId_;
		resourcesChange_ = ((other.resourcesChange_ != null) ? other.resourcesChange_.Clone() : null);
		actions_ = other.actions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitEatingAction Clone()
	{
		return new FRUnitEatingAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FRUnitEatingAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FRUnitEatingAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetUnitIncId != other.TargetUnitIncId)
		{
			return false;
		}
		if (!object.Equals(ResourcesChange, other.ResourcesChange))
		{
			return false;
		}
		if (!actions_.Equals(other.actions_))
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
		if (TargetUnitIncId != 0)
		{
			num ^= TargetUnitIncId.GetHashCode();
		}
		if (resourcesChange_ != null)
		{
			num ^= ResourcesChange.GetHashCode();
		}
		num ^= ((object)actions_).GetHashCode();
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
		if (TargetUnitIncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TargetUnitIncId);
		}
		if (resourcesChange_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)ResourcesChange);
		}
		actions_.WriteTo(ref output, _repeated_actions_codec);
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
		if (TargetUnitIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetUnitIncId);
		}
		if (resourcesChange_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ResourcesChange);
		}
		num += actions_.CalculateSize(_repeated_actions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FRUnitEatingAction other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TargetUnitIncId != 0)
		{
			TargetUnitIncId = other.TargetUnitIncId;
		}
		if (other.resourcesChange_ != null)
		{
			if (resourcesChange_ == null)
			{
				ResourcesChange = new FRUnitResourcesChangeAction();
			}
			ResourcesChange.MergeFrom(other.ResourcesChange);
		}
		actions_.Add((IEnumerable<FloroRanchUnitActionMsg>)other.actions_);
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
				TargetUnitIncId = input.ReadInt32();
				break;
			case 18u:
				if (resourcesChange_ == null)
				{
					ResourcesChange = new FRUnitResourcesChangeAction();
				}
				input.ReadMessage((IMessage)(object)ResourcesChange);
				break;
			case 26u:
				actions_.AddEntriesFrom(ref input, _repeated_actions_codec);
				break;
			}
		}
	}
}
