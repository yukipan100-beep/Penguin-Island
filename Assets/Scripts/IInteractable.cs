
public interface IInteractable
{
    void Interact(PlayerController player); //Fキーを押したときの処理

    bool CanInteract(PlayerController player); //Fキーを押せるか

    string GetPromptText(); //Fキーを押せるときに表示するテキスト
}
