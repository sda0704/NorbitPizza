
window.safeOpenPayment = function () {
    const savedCart = JSON.parse(localStorage.getItem('norbitCart') || '[]');
    if (savedCart.length === 0) {
        alert('Корзина пуста!');
        return;
    }

    const discount = window.discount || 0;
    const totalTrx = savedCart.reduce((s, i) => s + i.priceTrx, 0) * (1 - discount / 100);
    const totalUsdt = (totalTrx * 0.24).toFixed(2);

    document.getElementById('pay-amount-trx').textContent = totalTrx.toFixed(2) + ' TRX';
    document.getElementById('pay-amount-usdt').textContent = totalUsdt + ' USDT';

    document.getElementById('tip-container').style.display = 'block';
    document.getElementById('nft-drop').style.display = 'block';

    document.getElementById('cart-modal')?.classList.remove('active');
    document.getElementById('pay-modal').classList.add('active');
    document.body.style.overflow = 'hidden';
};

// === ЧАЕВЫЕ ===
window.addTip = function (amount) {
    const currentText = document.getElementById('pay-amount-trx').textContent;
    const currentTotal = parseFloat(currentText) || 0; // На случай, если парсинг не сработает
    const newTotal = (currentTotal + amount).toFixed(2);
    document.getElementById('pay-amount-trx').textContent = newTotal + ' TRX';
    document.getElementById('pay-amount-usdt').textContent = (newTotal * 0.24).toFixed(2) + ' USDT';
    confetti({ particleCount: 150, spread: 80 });
};

// === ОПЛАТА С АДРЕСОМ И СОХРАНЕНИЕМ В ТВОЮ БД ===
window.paid = async function () {
    const address = document.getElementById('delivery-address')?.value.trim();
    if (!address) return alert('Введи адрес доставки, братан!');

    const savedCart = JSON.parse(localStorage.getItem('norbitCart') || '[]');
    const totalTrx = parseFloat(document.getElementById('pay-amount-trx').textContent);
    const totalUsdt = parseFloat(document.getElementById('pay-amount-usdt').textContent);

    try {
       
        const response = await fetch('/api/order', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                totalTrx,
                totalUsdt,
                address: address, 
                items: savedCart.map(i => ({
                    id: i.id,
                    name: i.name,
                    priceTrx: i.priceTrx
                }))
            })
        });

        if (!response.ok) {
            const errorData = await response.json();
            throw new Error(errorData.message || 'Ошибка сервера');
        }

        const result = await response.json();
        console.log("Заказ успешно создан:", result);

        confetti({ particleCount: 500, spread: 120, origin: { y: 0.6 } });
        alert(`Заказ принят!\nАдрес: ${address}\nКурьер уже летит на реактивной пицце!\n\nNFT в пути на твой кошелёк`);

        localStorage.setItem('norbitCart', '[]');
        document.getElementById('cart-count').textContent = '0';
        document.getElementById('pay-modal').classList.remove('active');
        document.body.style.overflow = '';
        setTimeout(() => location.reload(), 3000);

    } catch (err) {
        alert('Ошибка отправки заказа — но мы уже чиним!');
        console.error(err);
    }
};