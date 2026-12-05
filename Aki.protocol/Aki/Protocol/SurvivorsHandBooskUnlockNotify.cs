using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SurvivorsHandBooskUnlockNotify)]
public sealed class SurvivorsHandBooskUnlockNotify : IMessage<SurvivorsHandBooskUnlockNotify>, IMessage, IEquatable<SurvivorsHandBooskUnlockNotify>, IDeepCloneable<SurvivorsHandBooskUnlockNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 6;

	private int activityId_;

	public const int UnlockWeaponHandBooksFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_unlockWeaponHandBooks_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> unlockWeaponHandBooks_ = new RepeatedField<int>();

	public const int UnlockRoleHandBooksFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_unlockRoleHandBooks_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> unlockRoleHandBooks_ = new RepeatedField<int>();

	public const int UnlockItemHandBooksFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_unlockItemHandBooks_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> unlockItemHandBooks_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockWeaponHandBooks => unlockWeaponHandBooks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockRoleHandBooks => unlockRoleHandBooks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockItemHandBooks => unlockItemHandBooks_;

	public static SurvivorsHandBooskUnlockNotify Create()
	{
		return new SurvivorsHandBooskUnlockNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsHandBooskUnlockNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsHandBooskUnlockNotify(SurvivorsHandBooskUnlockNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		unlockWeaponHandBooks_ = other.unlockWeaponHandBooks_.Clone();
		unlockRoleHandBooks_ = other.unlockRoleHandBooks_.Clone();
		unlockItemHandBooks_ = other.unlockItemHandBooks_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsHandBooskUnlockNotify Clone()
	{
		return new SurvivorsHandBooskUnlockNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsHandBooskUnlockNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsHandBooskUnlockNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!unlockWeaponHandBooks_.Equals(other.unlockWeaponHandBooks_))
		{
			return false;
		}
		if (!unlockRoleHandBooks_.Equals(other.unlockRoleHandBooks_))
		{
			return false;
		}
		if (!unlockItemHandBooks_.Equals(other.unlockItemHandBooks_))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= ((object)unlockWeaponHandBooks_).GetHashCode();
		num ^= ((object)unlockRoleHandBooks_).GetHashCode();
		num ^= ((object)unlockItemHandBooks_).GetHashCode();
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
		unlockWeaponHandBooks_.WriteTo(ref output, _repeated_unlockWeaponHandBooks_codec);
		unlockItemHandBooks_.WriteTo(ref output, _repeated_unlockItemHandBooks_codec);
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(ActivityId);
		}
		unlockRoleHandBooks_.WriteTo(ref output, _repeated_unlockRoleHandBooks_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += unlockWeaponHandBooks_.CalculateSize(_repeated_unlockWeaponHandBooks_codec);
		num += unlockRoleHandBooks_.CalculateSize(_repeated_unlockRoleHandBooks_codec);
		num += unlockItemHandBooks_.CalculateSize(_repeated_unlockItemHandBooks_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsHandBooskUnlockNotify other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			unlockWeaponHandBooks_.Add((IEnumerable<int>)other.unlockWeaponHandBooks_);
			unlockRoleHandBooks_.Add((IEnumerable<int>)other.unlockRoleHandBooks_);
			unlockItemHandBooks_.Add((IEnumerable<int>)other.unlockItemHandBooks_);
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
			case 32u:
			case 34u:
				unlockWeaponHandBooks_.AddEntriesFrom(ref input, _repeated_unlockWeaponHandBooks_codec);
				break;
			case 40u:
			case 42u:
				unlockItemHandBooks_.AddEntriesFrom(ref input, _repeated_unlockItemHandBooks_codec);
				break;
			case 48u:
				ActivityId = input.ReadInt32();
				break;
			case 64u:
			case 66u:
				unlockRoleHandBooks_.AddEntriesFrom(ref input, _repeated_unlockRoleHandBooks_codec);
				break;
			}
		}
	}
}
