
public class MyList<T>
{
    private T[] _buffer;
    private int _size;
    private int _capacity;

    public MyList()
    {
        _capacity = 4;
        _buffer = new T[_capacity];
        _size = 0;
    }

    public MyList(int cap)
    {
        if (cap < 0)
            throw new ArgumentOutOfRangeException(nameof(cap));

        _capacity = cap;
        _buffer = new T[_capacity];
        _size = 0;
    }

    public int Size => _size;

    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value));

            if (value == _capacity)
                return;

            if (value < _size)
                _size = value;

            T[] newBuffer = new T[value];
            for (int i = 0; i < _size; i++)
                newBuffer[i] = _buffer[i];

            _buffer = newBuffer;
            _capacity = value;
        }
    }

    public void Add(T el)
    {
        if (_size == _capacity)
            Capacity = _capacity == 0 ? 4 : _capacity * 2;

        _buffer[_size] = el;
        _size++;
    }

    public void Erase(int idx)
    {
        if (idx < 0 || idx >= _size)
            throw new IndexOutOfRangeException();

        for (int i = idx; i < _size - 1; i++)
            _buffer[i] = _buffer[i + 1];

        _size--;
        _buffer[_size] = default!;
    }

    public T this[int idx]
    {
        get
        {
            if (idx < 0 || idx >= _size)
                throw new IndexOutOfRangeException();
            return _buffer[idx];
        }
        set
        {
            if (idx < 0 || idx >= _size)
                throw new IndexOutOfRangeException();
            _buffer[idx] = value;
        }
    }
}
