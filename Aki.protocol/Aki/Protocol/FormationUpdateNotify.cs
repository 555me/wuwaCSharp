using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FormationUpdateNotify)]
public sealed class FormationUpdateNotify : IMessage<FormationUpdateNotify>, IMessage, IEquatable<FormationUpdateNotify>, IDeepCloneable<FormationUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RemoveFormationIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_removeFormationIds_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> removeFormationIds_ = new RepeatedField<int>();

	public const int FormationFieldNumber = 12;

	private static readonly FieldCodec<FightFormation> _repeated_formation_codec = FieldCodec.ForMessage<FightFormation>(98u, FightFormation.Parser);

	private readonly RepeatedField<FightFormation> formation_ = new RepeatedField<FightFormation>();

	public const int FormationIdFieldNumber = 6;

	private int formationId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RemoveFormationIds => removeFormationIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FightFormation> Formation => formation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FormationId
	{
		get
		{
			return formationId_;
		}
		set
		{
			formationId_ = value;
		}
	}

	public static FormationUpdateNotify Create()
	{
		return new FormationUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FormationUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FormationUpdateNotify(FormationUpdateNotify other)
		: this()
	{
		removeFormationIds_ = other.removeFormationIds_.Clone();
		formation_ = other.formation_.Clone();
		formationId_ = other.formationId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FormationUpdateNotify Clone()
	{
		return new FormationUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FormationUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FormationUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!removeFormationIds_.Equals(other.removeFormationIds_))
		{
			return false;
		}
		if (!formation_.Equals(other.formation_))
		{
			return false;
		}
		if (FormationId != other.FormationId)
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
		num ^= ((object)removeFormationIds_).GetHashCode();
		num ^= ((object)formation_).GetHashCode();
		if (FormationId != 0)
		{
			num ^= FormationId.GetHashCode();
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
		if (FormationId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(FormationId);
		}
		formation_.WriteTo(ref output, _repeated_formation_codec);
		removeFormationIds_.WriteTo(ref output, _repeated_removeFormationIds_codec);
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
		num += removeFormationIds_.CalculateSize(_repeated_removeFormationIds_codec);
		num += formation_.CalculateSize(_repeated_formation_codec);
		if (FormationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FormationId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FormationUpdateNotify other)
	{
		if (other != null)
		{
			removeFormationIds_.Add((IEnumerable<int>)other.removeFormationIds_);
			formation_.Add((IEnumerable<FightFormation>)other.formation_);
			if (other.FormationId != 0)
			{
				FormationId = other.FormationId;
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
			case 48u:
				FormationId = input.ReadInt32();
				break;
			case 98u:
				formation_.AddEntriesFrom(ref input, _repeated_formation_codec);
				break;
			case 104u:
			case 106u:
				removeFormationIds_.AddEntriesFrom(ref input, _repeated_removeFormationIds_codec);
				break;
			}
		}
	}
}
