window.cart = JSON.parse(localStorage.getItem('norbitCart') || '[]');
window.discount = 0;

document.addEventListener('DOMContentLoaded', () => {
    loadMenu();
    updateCartDisplay();
    document.querySelectorAll('input[name="cat"], input[name="size"]').forEach(i => i.addEventListener('change', loadMenu));
    document.getElementById('mic-btn')?.addEventListener('click', startVoiceRecognition);
});

function loadMenu() {
    fetch('/api/menu')
        .then(r => r.json())
        .then(pizzas => {
            const menu = document.getElementById('menu');
            menu.innerHTML = '';
            const cat = document.querySelector('input[name="cat"]:checked').value;
            const size = document.querySelector('input[name="size"]:checked').value;

            pizzas.forEach(p => {
                if (cat !== 'all' && !p.category.includes(cat)) return;
                if (size !== 'all' && p.size !== size) return;

                const card = document.createElement('div');
                card.className = 'pizza-card';
                card.innerHTML = `
                    <div class="pizza-img">
                        <img src="${p.imageUrl}" alt="${p.name}">
                       <div class="price">
    ${p.priceTrx} TRX<br>
    <span style="font-size:0.8rem;color:#aaa;">≈ ${(p.priceTrx * 0.24).toFixed(2)} USDT</span>
</div>
                    </div>
                    <div class="pizza-info">
                        <h3>${p.name} ${p.isSpicy ? 'Hot' : ''}</h3>
                        <p class="description">${p.description}</p>
                        <button class="add-btn" onclick="addToCart(${p.id}, '${p.name.replace(/'/g, "\\'")}', ${p.priceTrx})">
                            В корзину
                        </button>
                    </div>
                `;
                menu.appendChild(card);
            });
        })
        .catch(() => document.getElementById('menu').innerHTML = '<p style="color:#f55;text-align:center;">Norbit спит...</p>');
}

function addToCart(id, name, priceTrx) {
    cart.push({ id, name, priceTrx });
    localStorage.setItem('norbitCart', JSON.stringify(cart));
    updateCartDisplay();
    confetti({ particleCount: 120, spread: 70, origin: { y: 0.6 } });
}

function updateCartDisplay() {
    document.getElementById('cart-count').textContent = cart.length;
}

// === МОДАЛКИ ===
function showModal(id) {
    document.getElementById(id).classList.add('active');
    document.body.style.overflow = 'hidden';
}
function closeModal(id) {
    document.getElementById(id).classList.remove('active');
    if (!document.querySelector('.modal.active')) document.body.style.overflow = '';
}

function openRoulette() { showModal('roulette-modal'); drawWheel(); }
function openVoice() { showModal('voice-modal'); }
function openCart() { renderCart(); showModal('cart-modal'); }

// === КОРЗИНА + КНОПКА ОПЛАТЫ ===
function renderCart() {
    const container = document.getElementById('cart-items');
    if (cart.length === 0) {
        container.innerHTML = '<p style="text-align:center;color:#999;padding:60px;">Корзина пуста</p>';
        return;
    }
    const total = cart.reduce((s, i) => s + i.priceTrx, 0);
    const final = total * (1 - window.discount / 100);

    container.innerHTML = cart.map((item, i) => `
        <div class="cart-item">
            <div>${item.name} — ${item.priceTrx} TRX</div>
            <button onclick="removeFromCart(${i})" style="color:#ff3355;background:none;border:none;font-size:2rem;cursor:pointer;">×</button>
        </div>
    `).join('') + `
        <div style="margin-top:30px;padding-top:20px;border-top:2px solid #39ff14;">
            <input type="text" id="coupon-input" class="coupon-input" placeholder="Купон">
            <button onclick="applyCoupon()" style="width:100%;margin:15px 0;padding:14px;background:#39ff14;color:#000;border:none;border-radius:50px;font-weight:900;">Применить</button>
            ${window.discount > 0 ? `<p style="color:#39ff14;text-align:center;font-weight:bold;">Скидка ${window.discount}%!</p>` : ''}
         <div style="font-size:2rem;color:#aaa;text-align:center;margin:10px 0;">
        ≈ ${(final * 0.24).toFixed(2)} USDT
    </div>
    <div style="font-size:2.5rem;color:#ffd700;text-align:center;margin:20px 0;font-weight:900;">
        Итого: ${final.toFixed(2)} TRX
    </div>
            <button id="pay-btn-safe" onclick="handlePaymentClick()" style="width:100%;padding:22px;background:#ffd700;color:#000;border:none;border-radius:50px;font-size:1.8rem;font-weight:900;cursor:pointer;">
                ПЕРЕЙТИ К ОПЛАТЕ
            </button>
        </div>
    `;
}


function handlePaymentClick() {
   
    window.safeOpenPayment();
}

function removeFromCart(i) { cart.splice(i, 1); localStorage.setItem('norbitCart', JSON.stringify(cart)); renderCart(); updateCartDisplay(); }
function applyCoupon() {
    const code = document.getElementById('coupon-input')?.value.trim().toUpperCase() || '';
    const coupons = { ROULETTE30: 30, ROULETTE50: 50, FREEDRINK: 20, NORBIT100: 100 };
    if (coupons[code]) {
        window.discount = coupons[code];
        renderCart();
        updateCartDisplay();
        confetti({ particleCount: 200, spread: 100 });
    }
}

// === РУЛЕТКА ===
function drawWheel() {
    const c = document.getElementById('wheel'); if (!c) return;
    const ctx = c.getContext('2d');
    const p = ["ROULETTE30", "FREEDRINK", "ROULETTE50", "Попробуй ещё", "NORBIT100", "Попробуй ещё", "ROULETTE30", "FREEDRINK"];

    p.forEach((t, i) => {
       
        ctx.fillStyle = i % 2 ? '#111' : '#222';
        ctx.beginPath();
        ctx.moveTo(200, 200); // Центр круга
        ctx.arc(200, 200, 180, i * 45 * Math.PI / 180, (i + 1) * 45 * Math.PI / 180); // Дуга сегмента
        ctx.fill();

       
        ctx.save();

        
        ctx.translate(200, 200);
       
        ctx.rotate((i + 0.5) * 45 * Math.PI / 180);

        
        ctx.fillStyle = '#39ff14';
       
        ctx.font = 'bold 18px Orbitron'; 

        ctx.fillText(t, 35, 10);

     
        ctx.restore();
    });
}
let spinning = false;
function spinWheel() {
    if (spinning) return; spinning = true; confetti({ particleCount: 200, spread: 90 });
    let rot = 1440 + Math.random() * 360, cur = 0; const w = document.getElementById('wheel');
    const anim = () => {
        cur += rot; rot *= 0.96; w.style.transform = `rotate(${cur}deg)`; if (rot < 0.5) {
            spinning = false;
            const win = Math.floor(((360 - (cur % 360)) % 360) / 45);
            const code = ["ROULETTE30", "FREEDRINK", "ROULETTE50", "Попробуй ещё", "NORBIT100", "Попробуй ещё", "ROULETTE30", "FREEDRINK"][win];
            document.getElementById('result').textContent = code === "Попробуй ещё" ? code : `ТЫ ВЫИГРАЛ: ${code}!`;
            if (code !== "Попробуй ещё") alert(`Купон ${code} — вставь в корзине!`);
            return;
        } requestAnimationFrame(anim);
    }; anim();
}

// === ГОЛОС ===
function startVoiceRecognition() {
    if (!('SpeechRecognition' in window || 'webkitSpeechRecognition' in window)) {
        document.getElementById('voice-text').textContent = 'Голос не поддерживается в твоём браузере';
        return;
    }
    const Recognition = window.SpeechRecognition || webkitSpeechRecognition;
    const rec = new Recognition();
    rec.lang = 'ru-RU';
    rec.onresult = e => {
        const text = e.results[0][0].transcript;
        document.getElementById('voice-text').textContent = `Ты сказал: ${text}`;
        const utter = new SpeechSynthesisUtterance('Принял, братан! Добавляю в корзину!');
        utter.lang = 'ru-RU';
        speechSynthesis.speak(utter);
    };
    rec.onerror = () => document.getElementById('voice-text').textContent = 'Ошибка микрофона';
    rec.start();
}

updateCartDisplay();