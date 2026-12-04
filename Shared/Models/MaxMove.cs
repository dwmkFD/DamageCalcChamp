using System.Collections.Generic;

namespace DamageCalcChamp.Shared.Models
{
    /// <summary>
    /// ダイマックス技・キョダイマックス技・Z技に変換された技の、詳細表示用の情報
    /// </summary>
    public class ConvertedMoveInfo
    {
        public string Kind = "";          // "ダイマックス技" / "キョダイマックス技" / "Z技"
        public string Name = "";          // 変換後の技名
        public string Type = "";          // 変換後のタイプ
        public long Power;                // 変換後の威力
        public string StrExp = "";        // 追加効果（未登録なら空）
        public string OriginalName = "";  // 元の技名
    }

    /// <summary>
    /// ダイマックス技・キョダイマックス技の名前と追加効果の表
    /// 威力は DamageCalc.CalcDynamaxPower で計算する
    /// </summary>
    public static class MaxMoveTable
    {
        // タイプ → ダイマックス技
        private static readonly Dictionary<string, string> MaxMoves = new() {
            { "ノーマル", "ダイアタック" },     { "ほのお", "ダイバーン" },       { "みず", "ダイストリーム" },
            { "でんき", "ダイサンダー" },       { "くさ", "ダイソウゲン" },       { "こおり", "ダイアイス" },
            { "かくとう", "ダイナックル" },     { "どく", "ダイアシッド" },       { "じめん", "ダイアース" },
            { "ひこう", "ダイジェット" },       { "エスパー", "ダイサイコ" },     { "むし", "ダイワーム" },
            { "いわ", "ダイロック" },           { "ゴースト", "ダイホロウ" },     { "ドラゴン", "ダイドラグーン" },
            { "あく", "ダイアーク" },           { "はがね", "ダイスチル" },       { "フェアリー", "ダイフェアリー" },
        };

        // ポケモン → (キョダイマックス技になるタイプ, キョダイマックス技)
        // それ以外のタイプの技は、通常のダイマックス技になる
        private static readonly Dictionary<string, (string Type, string Name)> GigantamaxMoves = new() {
            { "フシギバナ", ( "くさ", "キョダイベンタツ" ) },
            { "リザードン", ( "ほのお", "キョダイゴクエン" ) },
            { "カメックス", ( "みず", "キョダイホウゲキ" ) },
            { "バタフリー", ( "むし", "キョダイコワク" ) },
            { "ピカチュウ", ( "でんき", "キョダイバンライ" ) },
            { "ニャース", ( "ノーマル", "キョダイコバン" ) },
            { "カイリキー", ( "かくとう", "キョダイシンゲキ" ) },
            { "ゲンガー", ( "ゴースト", "キョダイゲンエイ" ) },
            { "キングラー", ( "みず", "キョダイホウマツ" ) },
            { "ラプラス", ( "こおり", "キョダイセンリツ" ) },
            { "イーブイ", ( "ノーマル", "キョダイホーヨー" ) },
            { "カビゴン", ( "ノーマル", "キョダイサイセイ" ) },
            { "ダストダス", ( "どく", "キョダイシュウキ" ) },
            { "メルメタル", ( "はがね", "キョダイユウゲキ" ) },
            { "ゴリランダー", ( "くさ", "キョダイコランダ" ) },
            { "エースバーン", ( "ほのお", "キョダイカキュウ" ) },
            { "インテレオン", ( "みず", "キョダイソゲキ" ) },
            { "アーマーガア", ( "ひこう", "キョダイフウゲキ" ) },
            { "イオルブ", ( "エスパー", "キョダイテンドウ" ) },
            { "カジリガメ", ( "いわ", "キョダイガンジン" ) },
            { "セキタンザン", ( "いわ", "キョダイフンセキ" ) },
            { "アップリュー", ( "くさ", "キョダイサンゲキ" ) },
            { "タルップル", ( "くさ", "キョダイカンロ" ) },
            { "サダイジャ", ( "じめん", "キョダイサジン" ) },
            { "ストリンダー", ( "でんき", "キョダイカンデン" ) },
            { "マルヤクデ", ( "ほのお", "キョダイヒャッカ" ) },
            { "ブリムオン", ( "エスパー", "キョダイテンバツ" ) },
            { "オーロンゲ", ( "あく", "キョダイスイマ" ) },
            { "マホイップ", ( "フェアリー", "キョダイダンエン" ) },
            { "ダイオウドウ", ( "はがね", "キョダイコウジン" ) },
            { "ジュラルドン", ( "ドラゴン", "キョダイゲンスイ" ) },
            { "ウーラオス(いちげきのかた)", ( "あく", "キョダイイチゲキ" ) },
            { "ウーラオス(れんげきのかた)", ( "みず", "キョダイレンゲキ" ) },
        };

        // 追加効果。ここに記載が無い技は、詳細ダイアログに技名と威力だけを表示する
        // 例: { "ダイジェット", "味方全体の『すばやさ』ランクが1段階上がる。" },
        private static readonly Dictionary<string, string> Effects = new() {
        };

        /// <summary>
        /// 変換後の技名と種類を返す
        /// </summary>
        /// <param name="moveType">タイプ変化（スキン系特性など）を反映した後の技のタイプ</param>
        public static (string Name, string Kind) GetMaxMove( string moveType, bool isGigantamax, string pokemonName )
        {
            if ( isGigantamax
                && GigantamaxMoves.TryGetValue( pokemonName, out var gmax )
                && gmax.Type == moveType )
            {
                return ( gmax.Name, "キョダイマックス技" );
            }
            return ( MaxMoves.TryGetValue( moveType, out var name ) ? name : "ダイマックス技", "ダイマックス技" );
        }

        public static string GetEffect( string maxMoveName )
        {
            return Effects.TryGetValue( maxMoveName, out var text ) ? text : "";
        }
    }
}
