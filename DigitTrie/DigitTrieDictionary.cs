using System;

/// <summary>
/// 非推奨: 代わりに DictionaryTrie を使用してください。
/// </summary>
/// <typeparam name="T">格納するデータの型</typeparam>
/// 数値の各桁を木構造で管理する汎用データ構造（Digit Trie）。
/// 各ノードは 0～9 の子を最大10個持ち、探索は O(桁数) で完了。
/// List や Dictionary を使わず、配列による高速アクセスを実現。
public class DigitTrie<T>
{
    /// <summary>
    /// Trie内部で使われるノード構造を表すクラス。
    /// 各ノードは 0～9 の子ノードを持ち、終端ノードには値を格納できる。
    /// </summary>
    private class Node
    {
        public Node[] Children = new Node[10]; // 各桁(0～9)に対応する子ノード
        public bool IsEnd;                     // このノードが値の終端であるかどうか
        public T Value;                        // 対応する値（終端ノードのみ有効）
    }

    private Node root = new Node(); // ルートノード（桁の最上位）

    /// <summary>
    /// 数値をキーとして値を追加。既に同じキーがある場合は上書き。
    /// </summary>
    /// <param name="number">登録するキー（整数）</param>
    /// <param name="value">対応する値</param>
    public void Add(int number, T value)
    {
        // 数値を桁ごとに分解（例: 123 → [1, 2, 3]）
        int[] digits = GetDigits(number);
        Node node = root;

        // 各桁を辿ってノードを作成／進行
        for (int i = 0; i < digits.Length; i++)
        {
            int d = digits[i];
            if (node.Children[d] == null)
                node.Children[d] = new Node(); // 必要なら新ノード生成

            node = node.Children[d]; // 次の桁へ進む
        }

        // 最終ノードを終端とし、値を格納
        node.IsEnd = true;
        node.Value = value;
    }

    /// <summary>
    /// 指定したキーの値を取得。
    /// </summary>
    /// <param name="number">検索するキー</param>
    /// <param name="value">取得結果（見つかった場合のみ代入）</param>
    /// <returns>存在すれば true、存在しなければ false</returns>
    public bool TryGetValue(int number, out T value)
    {
        Node node = FindNode(number);
        if (node != null && node.IsEnd)
        {
            value = node.Value; // 終端ノードの値を返す
            return true;
        }

        value = default; // 見つからなかった場合は既定値を返す
        return false;
    }

    /// <summary>
    /// 指定した数値キーが登録されているかを確認。
    /// </summary>
    /// <param name="number">検索するキー</param>
    /// <returns>存在すれば true、存在しなければ false</returns>
    public bool ContainsKey(int number)
    {
        Node node = FindNode(number);
        return node != null && node.IsEnd;
    }

    /// <summary>
    /// 指定したキーを削除。
    /// </summary>
    /// <param name="number">削除するキー</param>
    /// <returns>削除が成功した場合は true、存在しない場合は false</returns>
    public bool Remove(int number)
    {
        return RemoveRecursive(root, GetDigits(number), 0);
    }

    // 再帰的に削除を行う内部関数
    private bool RemoveRecursive(Node node, int[] digits, int depth)
    {
        if (node == null) return false; // ノードが存在しない

        // 最後の桁に到達した場合
        if (depth == digits.Length)
        {
            if (!node.IsEnd) return false; // 値が存在しない
            node.IsEnd = false;
            node.Value = default;
            return true;
        }

        int d = digits[depth];
        if (RemoveRecursive(node.Children[d], digits, depth + 1))
        {
            // 子ノードが空になった場合、メモリを解放
            if (IsNodeEmpty(node.Children[d]))
                node.Children[d] = null;
            return true;
        }
        return false;
    }

    // ノードが空であれば true を返す
    private static bool IsNodeEmpty(Node node)
    {
        if (node == null) return true;
        if (node.IsEnd) return false;
        for (int i = 0; i < 10; i++)
            if (node.Children[i] != null)
                return false;
        return true;
    }

    // 指定したキーに対応するノードを探索
    private Node FindNode(int number)
    {
        int[] digits = GetDigits(number);
        Node node = root;

        for (int i = 0; i < digits.Length; i++)
        {
            int d = digits[i];
            node = node.Children[d];
            if (node == null)
                return null; // 見つからなかった
        }

        return node; // 最後のノードを返す
    }

    // 数値を桁ごとの配列に変換（例: 123 → [1,2,3]）
    private static int[] GetDigits(int number)
    {
        if (number == 0)
            return new int[] { 0 };

        int n = Math.Abs(number);
        int length = (int)Math.Floor(Math.Log10(n)) + 1;
        int[] digits = new int[length];

        for (int i = length - 1; i >= 0; i--)
        {
            digits[i] = n % 10;
            n /= 10;
        }

        return digits;
    }
}

/// <summary>
/// 文字列キーを数値列に変換して DigitTrie に保存する辞書構造。
/// 通常の Dictionary<string, T> と似た感覚で利用できる。
/// </summary>
public class DictionaryTrie<T>
{
    private readonly DigitTrie<T> trie = new DigitTrie<T>();

    /// <summary>
    /// 内部で使う：文字列を数字列に変換。
    /// 'a'～'z', 'A'～'Z'なども数字にマッピング。
    /// </summary>
    private static int StringToDigits(string key)
    {
        // 各文字を「0～9」に収まる範囲に変換する（固定マッピング）
        int[] digits = new int[key.Length];
        for (int i = 0; i < key.Length; i++)
        {
            char c = key[i];

            // 英字を数値化 (例: 'a'→10, 'b'→11 ... 'z'→35)
            if (char.IsLetter(c))
            {
                digits[i] = char.ToLower(c) - 'a' + 10;
            }
            // 数字文字の場合 0～9に変換
            else if (char.IsDigit(c))
            {
                digits[i] = c - '0';
            }
            // その他の文字はサポートしない
            else
            {
                throw new ArgumentException($"The key '{key}' contains an unsupported character '{c}'. Only alphanumeric characters are allowed.");
            }
        }
        int result = 0;
        for (int i = 0; i < digits.Length; i++)
        {
            result += digits[i] * i * 36;
        }
        //Console.WriteLine($"key:{key} => {result}");
        return result;
    }

    /// <summary>文字をキーとして値を追加。既に同じキーがある場合は上書き。</summary>
    /// <param name="number">登録するキー</param>
    /// <param name="value">対応する値</param>
    public void Add(string key, T value)
    {
        trie.Add(StringToDigits(key), value);
    }

    /// <summary>文字列キーに対応する値を取得・変更</summary>
    public T this[string key]
    {
        get
        {
            if (trie.TryGetValue(StringToDigits(key), out T value))
                return value;
            throw new KeyNotFoundException($"Key '{key}' not found.");
        }
        set
        {
            trie.Add(StringToDigits(key), value);
        }
    }

    /// <summary>指定したキーの値を取得。</summary>
    /// /// <param name="number">検索するキー</param>
    /// <param name="value">取得結果（見つかった場合のみ代入）</param>
    /// <returns>存在すれば true、存在しなければ false</returns>
    public bool TryGetValue(string key, out T value)
    {
        return trie.TryGetValue(StringToDigits(key), out value);
    }

    /// <summary>キーが存在するか確認</summary>
    /// /// <param name="number">検索するキー</param>
    /// <returns>存在すれば true、存在しなければ false</returns>
    public bool ContainsKey(string key)
    {
        return trie.ContainsKey(StringToDigits(key));
    }

    /// <summary>キーを削除</summary>
    /// /// <param name="number">削除するキー</param>
    /// <returns>削除が成功した場合は true、存在しない場合は false</returns>
    public bool Remove(string key)
    {
        return trie.Remove(StringToDigits(key));
    }
}