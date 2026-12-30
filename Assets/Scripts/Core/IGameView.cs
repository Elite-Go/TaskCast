/// 게임 상태를 보여 주거나 입력을 넘기는 부품. 씬에 놓기만 하면 Game이 시작할 때 찾아서 연결한다.
/// 새 부품을 만들 때 Game은 고치지 않아도 된다.
public interface IGameView
{
    void Bind(Session session);
}
