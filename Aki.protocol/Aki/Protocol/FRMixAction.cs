using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FRMixAction : IMessage<FRMixAction>, IMessage, IEquatable<FRMixAction>, IDeepCloneable<FRMixAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetUnitFieldNumber = 1;

	private FloroRanchPlayUnit targetUnit_;

	public const int MixMaterialIncIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_mixMaterialIncId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> mixMaterialIncId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayUnit TargetUnit
	{
		get
		{
			return targetUnit_;
		}
		set
		{
			targetUnit_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MixMaterialIncId => mixMaterialIncId_;

	public static FRMixAction Create()
	{
		return new FRMixAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRMixAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRMixAction(FRMixAction other)
		: this()
	{
		targetUnit_ = ((other.targetUnit_ != null) ? other.targetUnit_.Clone() : null);
		mixMaterialIncId_ = other.mixMaterialIncId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRMixAction Clone()
	{
		return new FRMixAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FRMixAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FRMixAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TargetUnit, other.TargetUnit))
		{
			return false;
		}
		if (!mixMaterialIncId_.Equals(other.mixMaterialIncId_))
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
		if (targetUnit_ != null)
		{
			num ^= TargetUnit.GetHashCode();
		}
		num ^= ((object)mixMaterialIncId_).GetHashCode();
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
		if (targetUnit_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)TargetUnit);
		}
		mixMaterialIncId_.WriteTo(ref output, _repeated_mixMaterialIncId_codec);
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
		if (targetUnit_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TargetUnit);
		}
		num += mixMaterialIncId_.CalculateSize(_repeated_mixMaterialIncId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FRMixAction other)
	{
		if (other == null)
		{
			return;
		}
		if (other.targetUnit_ != null)
		{
			if (targetUnit_ == null)
			{
				TargetUnit = new FloroRanchPlayUnit();
			}
			TargetUnit.MergeFrom(other.TargetUnit);
		}
		mixMaterialIncId_.Add((IEnumerable<int>)other.mixMaterialIncId_);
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
				if (targetUnit_ == null)
				{
					TargetUnit = new FloroRanchPlayUnit();
				}
				input.ReadMessage((IMessage)(object)TargetUnit);
				break;
			case 16u:
			case 18u:
				mixMaterialIncId_.AddEntriesFrom(ref input, _repeated_mixMaterialIncId_codec);
				break;
			}
		}
	}
}
