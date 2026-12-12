
public interface IInteractable
{
    void Interact(PlayerEquipment equipment); //Fキーを押したときの処理

    bool CanInteract(PlayerEquipment equipment); //Fキーを押せるか

    string GetPromptText(); //Fキーを押せるときに表示するテキスト

    void IsOutLineVisible(bool visible);
}
