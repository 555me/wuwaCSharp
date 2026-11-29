using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class VarDefinePb : IMessage<VarDefinePb>, IMessage, IEquatable<VarDefinePb>, IDeepCloneable<VarDefinePb>, IBufferMessage
{
	public enum ValueOneofCase
	{
		None = 0,
		Boolean = 2,
		Int = 3,
		String = 4,
		Float = 5,
		Entity = 6,
		Quest = 7,
		QuestState = 8,
		Transform = 9,
		Prefab = 10
	}

	private static readonly MessageParser<VarDefinePb> _parser = new MessageParser<VarDefinePb>((Func<VarDefinePb>)(() => new VarDefinePb()));

	private UnknownFieldSet _unknownFields;

	public const int VarTypeFieldNumber = 1;

	private int varType_;

	public const int BooleanFieldNumber = 2;

	public const int IntFieldNumber = 3;

	public const int StringFieldNumber = 4;

	public const int FloatFieldNumber = 5;

	public const int EntityFieldNumber = 6;

	public const int QuestFieldNumber = 7;

	public const int QuestStateFieldNumber = 8;

	public const int TransformFieldNumber = 9;

	public const int PrefabFieldNumber = 10;

	private object value_;

	private ValueOneofCase valueCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<VarDefinePb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int VarType
	{
		get
		{
			return varType_;
		}
		set
		{
			varType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Boolean
	{
		get
		{
			if (!HasBoolean)
			{
				return false;
			}
			return (bool)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ValueOneofCase.Boolean;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBoolean => valueCase_ == ValueOneofCase.Boolean;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Int
	{
		get
		{
			if (!HasInt)
			{
				return 0L;
			}
			return (long)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ValueOneofCase.Int;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInt => valueCase_ == ValueOneofCase.Int;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string String
	{
		get
		{
			if (!HasString)
			{
				return "";
			}
			return (string)value_;
		}
		set
		{
			value_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
			valueCase_ = ValueOneofCase.String;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasString => valueCase_ == ValueOneofCase.String;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Float
	{
		get
		{
			if (!HasFloat)
			{
				return 0f;
			}
			return (float)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ValueOneofCase.Float;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFloat => valueCase_ == ValueOneofCase.Float;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Entity
	{
		get
		{
			if (!HasEntity)
			{
				return 0;
			}
			return (int)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ValueOneofCase.Entity;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEntity => valueCase_ == ValueOneofCase.Entity;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Quest
	{
		get
		{
			if (!HasQuest)
			{
				return 0;
			}
			return (int)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ValueOneofCase.Quest;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasQuest => valueCase_ == ValueOneofCase.Quest;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int QuestState
	{
		get
		{
			if (!HasQuestState)
			{
				return 0;
			}
			return (int)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ValueOneofCase.QuestState;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasQuestState => valueCase_ == ValueOneofCase.QuestState;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Transform Transform
	{
		get
		{
			if (valueCase_ != ValueOneofCase.Transform)
			{
				return null;
			}
			return (Transform)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ((value != null) ? ValueOneofCase.Transform : ValueOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Prefab
	{
		get
		{
			if (!HasPrefab)
			{
				return 0L;
			}
			return (long)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ValueOneofCase.Prefab;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPrefab => valueCase_ == ValueOneofCase.Prefab;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValueOneofCase ValueCase => valueCase_;

	public static VarDefinePb Create()
	{
		return new VarDefinePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VarDefinePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VarDefinePb(VarDefinePb other)
		: this()
	{
		varType_ = other.varType_;
		switch (other.ValueCase)
		{
		case ValueOneofCase.Boolean:
			Boolean = other.Boolean;
			break;
		case ValueOneofCase.Int:
			Int = other.Int;
			break;
		case ValueOneofCase.String:
			String = other.String;
			break;
		case ValueOneofCase.Float:
			Float = other.Float;
			break;
		case ValueOneofCase.Entity:
			Entity = other.Entity;
			break;
		case ValueOneofCase.Quest:
			Quest = other.Quest;
			break;
		case ValueOneofCase.QuestState:
			QuestState = other.QuestState;
			break;
		case ValueOneofCase.Transform:
			Transform = other.Transform.Clone();
			break;
		case ValueOneofCase.Prefab:
			Prefab = other.Prefab;
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VarDefinePb Clone()
	{
		return new VarDefinePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBoolean()
	{
		if (HasBoolean)
		{
			ClearValue();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInt()
	{
		if (HasInt)
		{
			ClearValue();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearString()
	{
		if (HasString)
		{
			ClearValue();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFloat()
	{
		if (HasFloat)
		{
			ClearValue();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEntity()
	{
		if (HasEntity)
		{
			ClearValue();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearQuest()
	{
		if (HasQuest)
		{
			ClearValue();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearQuestState()
	{
		if (HasQuestState)
		{
			ClearValue();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPrefab()
	{
		if (HasPrefab)
		{
			ClearValue();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearValue()
	{
		valueCase_ = ValueOneofCase.None;
		value_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VarDefinePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VarDefinePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (VarType != other.VarType)
		{
			return false;
		}
		if (Boolean != other.Boolean)
		{
			return false;
		}
		if (Int != other.Int)
		{
			return false;
		}
		if (String != other.String)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Float, other.Float))
		{
			return false;
		}
		if (Entity != other.Entity)
		{
			return false;
		}
		if (Quest != other.Quest)
		{
			return false;
		}
		if (QuestState != other.QuestState)
		{
			return false;
		}
		if (!object.Equals(Transform, other.Transform))
		{
			return false;
		}
		if (Prefab != other.Prefab)
		{
			return false;
		}
		if (ValueCase != other.ValueCase)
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
		if (VarType != 0)
		{
			num ^= VarType.GetHashCode();
		}
		if (HasBoolean)
		{
			num ^= Boolean.GetHashCode();
		}
		if (HasInt)
		{
			num ^= Int.GetHashCode();
		}
		if (HasString)
		{
			num ^= String.GetHashCode();
		}
		if (HasFloat)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Float);
		}
		if (HasEntity)
		{
			num ^= Entity.GetHashCode();
		}
		if (HasQuest)
		{
			num ^= Quest.GetHashCode();
		}
		if (HasQuestState)
		{
			num ^= QuestState.GetHashCode();
		}
		if (valueCase_ == ValueOneofCase.Transform)
		{
			num ^= Transform.GetHashCode();
		}
		if (HasPrefab)
		{
			num ^= Prefab.GetHashCode();
		}
		num ^= (int)valueCase_;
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
		if (VarType != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(VarType);
		}
		if (HasBoolean)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Boolean);
		}
		if (HasInt)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(Int);
		}
		if (HasString)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(String);
		}
		if (HasFloat)
		{
			output.WriteRawTag((byte)45);
			output.WriteFloat(Float);
		}
		if (HasEntity)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(Entity);
		}
		if (HasQuest)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(Quest);
		}
		if (HasQuestState)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(QuestState);
		}
		if (valueCase_ == ValueOneofCase.Transform)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)Transform);
		}
		if (HasPrefab)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(Prefab);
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
		if (VarType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VarType);
		}
		if (HasBoolean)
		{
			num += 2;
		}
		if (HasInt)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Int);
		}
		if (HasString)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(String);
		}
		if (HasFloat)
		{
			num += 5;
		}
		if (HasEntity)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Entity);
		}
		if (HasQuest)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Quest);
		}
		if (HasQuestState)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuestState);
		}
		if (valueCase_ == ValueOneofCase.Transform)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Transform);
		}
		if (HasPrefab)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Prefab);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(VarDefinePb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.VarType != 0)
		{
			VarType = other.VarType;
		}
		switch (other.ValueCase)
		{
		case ValueOneofCase.Boolean:
			Boolean = other.Boolean;
			break;
		case ValueOneofCase.Int:
			Int = other.Int;
			break;
		case ValueOneofCase.String:
			String = other.String;
			break;
		case ValueOneofCase.Float:
			Float = other.Float;
			break;
		case ValueOneofCase.Entity:
			Entity = other.Entity;
			break;
		case ValueOneofCase.Quest:
			Quest = other.Quest;
			break;
		case ValueOneofCase.QuestState:
			QuestState = other.QuestState;
			break;
		case ValueOneofCase.Transform:
			if (Transform == null)
			{
				Transform = new Transform();
			}
			Transform.MergeFrom(other.Transform);
			break;
		case ValueOneofCase.Prefab:
			Prefab = other.Prefab;
			break;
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
				VarType = input.ReadInt32();
				break;
			case 16u:
				Boolean = input.ReadBool();
				break;
			case 24u:
				Int = input.ReadInt64();
				break;
			case 34u:
				String = input.ReadString();
				break;
			case 45u:
				Float = input.ReadFloat();
				break;
			case 48u:
				Entity = input.ReadInt32();
				break;
			case 56u:
				Quest = input.ReadInt32();
				break;
			case 64u:
				QuestState = input.ReadInt32();
				break;
			case 74u:
			{
				Transform transform = new Transform();
				if (valueCase_ == ValueOneofCase.Transform)
				{
					transform.MergeFrom(Transform);
				}
				input.ReadMessage((IMessage)(object)transform);
				Transform = transform;
				break;
			}
			case 80u:
				Prefab = input.ReadInt64();
				break;
			}
		}
	}
}
