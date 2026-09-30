<template>
    <div style="margin-top: 50px; height: calc(100vh - 60px)" class="game-container">
        <div class="column" style="width:100%;height:21%">
            <div class="row text-bold" style="width:100%; height: 60%">
                <div class="col row q-py-md items-start">
                    <div class="timer-left-container col-12 text-center">
                        {{ getLabel('lbl_moves') }} 
                        <span v-if="showMoves">{{movesText?': '+movesText:' '}}</span>
                    </div>
                    <div v-if="showTimer" 
                         class="timer-container">
                        <div class="game-label q-px-md row items-center" 
                             :class="{ 
                                 'timer-adjusted': hasRequirements,
                                 'large-requirements': hasLargeRequirements 
                             }"
                             style="width:100%">
                            <GameTimer ref="gameTimerRef" @timeUp="handleTimeUp"></GameTimer>
                        </div>
                    </div>
                </div>
                <div class="col-shrink" style="margin: 0 -10px; z-index:2;">
                    <div class="stage-container row column items-center q-py-lg q-px-md">
                        <span class="text-h6 text-bold">{{ getLabel('lbl_stage') }}</span>
                        <span class="text-h6 text-bold q-pt-sm">{{ stageConfig.stage }}</span>
                    </div>
                </div>
                <div class="col row q-py-md items-start">
                    <div class="timer-right-container col-12 text-center">
                        {{ getLabel('lbl_score') }} {{ scoreText }}
                    </div>
                    <div class="powerups-container">
                        <PowerUps></PowerUps>
                    </div>
                </div>
            </div>
            <div v-if="stageConfig.targetGems || stageConfig.specialGems" 
                 class="requirements-panel">
                <StageRequirements 
                    ref="gameTargetsRef"
                    :targetGems="stageConfig.targetGems"
                    :specialGems="convertSpecialGems(stageConfig.specialGems)"
                    :theme="gameSettings.theme"
                />
            </div>
        </div>
        <div class="col-12 row justify-center game-label q-px-xs" v-show="showTargets">
                <TargetMoves ref="gameTargetsRef"></TargetMoves>
        </div>
        <div class="game-border custom-cursor row justify-center" style="height:60%; width: 100%">
            <div id="game-container"
                :style="{ width: '100%', height: '100%', filter: `brightness(${(gamePaused || pauseModalOpen || settingModalOpen) ? '0' : '1'})` }">
            </div>
        </div>
        <div class="col-xs-12 row justify-evenly items-center" style="height:13%;">
            <div class="col-xs-10 col-sm-12 row justify-center" style="max-height:60px;">
                <StarProgress class="col-xs-7 col-sm-5 col-md-5 row" :score="scoreText"
                    :starTargetRequirement="stageConfig.starTargetRequirement"></StarProgress>
            </div>
            <div class="col-12"></div>
            <div class="col-shrink q-px-md q-py-sm" v-if="stageNo<21">
                <div v-if="!gamePaused" class="cursor-pointer" @click="pauseGame()">
                    <q-img style="width: 50px;height: 100%;" src="assets/robot-dog/pause-btn.png"></q-img>
                </div>
                <div v-if="gamePaused" class="cursor-pointer" @click="resumeGame()">
                    <q-img style="width: 50px;height: 100%;" src="assets/robot-dog/next-btn.png"></q-img>
                </div>
            </div>
            <div class="col-xs-4 col-sm-6 row justify-center q-py-sm">
                <ScoreDisplay v-model="scoreText" ref="scoreDisplay" />
            </div>
            <div class="col-shrink q-px-md q-py-sm" v-if="stageNo<21">
                <div class="cursor-pointer " @click="() => openModal('setting')">
                    <q-img style="width: 50px;height: 100%;" src="assets/robot-dog/settings-btn.png"></q-img>
                </div>
            </div>
        </div>
        <PauseModal :key="pauseModalKey + '_pauseModalKey'" ref="pauseModalRef" v-model="pauseModalOpen"
            @resetGame="resetGame" @resume="() => closeModal('pause')">
        </PauseModal>
        <GameSettingsModal :key="gameSettingsModalKey + '_settingsModalKey'" ref="pauseModalRef"
            v-model="settingModalOpen" @resetGame="resetGame" @resume="() => closeModal('setting')">
        </GameSettingsModal>
        <GameEndModal :stage="stages[$route.query.stage - 1]" v-model="gameEndModalOpen" :scoreText="scoreText"
            :defeatReason="defeatReason" @resetGame="resetGame" :canProceedToNextStage="stageSuccess"/>

        <web-3-util v-if="WebConnected" :connectWalletObj="{ id: 'connectWallet' }" @initDone="applyVariables" />
        <treasure-chest-animation ref="treasureChest" />
          <!-- Commented out test button for future reference
    <button @click="testTreasureChest" style="position: fixed; top: 10px; left: 10px; z-index: 10000;">
      Test Treasure Chest
    </button>
    -->
    </div>

</template>

<script>
// import { onMounted, onUnmounted, ref, nextTick, defineEmits } from 'vue';
import Web3Util from "src/components/common/web3-util.vue";
import CONSTANTS from "../../../statics/constants";
import { mapState, mapGetters } from "vuex";
import { EventBus } from './EventBus';
import TreasureChestAnimation from "src/components/custom/TreasureChestAnimation.vue";
import { EventBus as TreasureEventBus} from 'src/services/TreasureChestService.js';  
import StartGame from './main';
import GameTimer from '../components/game-timer.vue';
import GameEndModal from '../components/modal/game-end-modal.vue';
import ScoreDisplay from '../components/score-display.vue';
import StarProgress from '../components/star-progress.vue';
import PauseModal from '../components/modal/pause-modal.vue';
import GameSettingsModal from '../components/modal/game-settings-modal.vue';
import TargetMoves from '../components/target-moves.vue';
import PowerUps from '../components/power-ups.vue';
import stages from './stages';
import CryptoJS from 'crypto-js';
import StageRequirements from '../components/stage-requirements.vue';
const envConf = {
    GAME_DURATION: process.env.GAME_DURATION,};
export default {
    data() {
        return {
            web3Vars: CONSTANTS.web3VarsInit,
            stageConfig: {
                stage: '',
                // type: stageTypes.SCORE_TIME_BASED,
                duration: 1, // in minutes
                starTargetRequirement: { 1: 150, 2: 250, 3: 300 }
            },
            GAME_STAGE: '',
            GAME_LENGTH: +envConf.GAME_DURATION || 1, // in minutes
            scene: null,
            game: null,
            
            // REFS and KEYS
            pauseModalKey: new Date().getTime(),
            gameSettingsModalKey: new Date().getTime(),
            currentStage: null,
            gameTimerRef: null,
            pauseModalRef: null,

            //MODALS
            gameEndModalOpen: false,
            pauseModalOpen: false,
            settingModalOpen: false,
            
            //STATUSES
            countdownStarted: false,
            gamePaused: false,
            initializing: true,

            //UI
            scoreText: 0,
            movesText: 0,

            //Imports
            stages,
            CONSTANTS,

            playId: null,
            playIdUsedMap: {},
            requirementsCompleted: false,
        };
    },
    components: {
        GameEndModal,
        PauseModal,
        GameSettingsModal,
        GameTimer,
        StarProgress,
        Web3Util,
        ScoreDisplay,
        TargetMoves,
        PowerUps,
        TreasureChestAnimation,
        StageRequirements
    },
    computed: {
        ...mapState(["config", "appUser", "zkWeb3"]),
        ...mapState({
            WebConnected: (state) => state.zkWeb3.WebConnected,
            gameSettings: (state) => {
                console.log('Game Settings:', state.game.gameSettings);
                return state.game.gameSettings;
            }
        }),
        ...mapGetters({
            stageCheck: 'game/stageCheck',
            getKey: "config/getKey",
        }),
        showTimer(){
           return this.stageConfig.type === CONSTANTS.stageTypes.SCORE_TIME_BASED || 
           this.stageConfig.type === CONSTANTS.stageTypes.TIME_MOVE_BASED || 
           this.stageConfig.type === CONSTANTS.stageTypes.TARGET_MOVE_BASED
        },
        showMoves(){
           return this.stageConfig.type === CONSTANTS.stageTypes.TIME_MOVE_BASED || 
           this.stageConfig.type === CONSTANTS.stageTypes.SCORE_MOVE_BASED
        },
        showTargets(){
           return this.stageConfig.type === CONSTANTS.stageTypes.TARGET_MOVE_BASED
        },
        stageSuccess() {
            if (!this.stageConfig) return false;

            // Check both requirements completion and score
            return this.requirementsCompleted && 
                   (+this.scoreText >= this.stageConfig.starTargetRequirement['1']);
        },
        stars() {
            if(!this.stageSuccess) return 0;

            const score = +this.scoreText;
            const starTargets = this.stageConfig.starTargetRequirement;

            let count = 0;

            if (score >= starTargets['1']) count++;
            if (score >= starTargets['2']) count++;
            if (score >= starTargets['3']) count++;

            return count;
        },
        stageNo(){
            return this.stageConfig.stage;
        },
        defeatReason() {
            if (!this.stageConfig) return '';
            
            // Check if stage has requirements
            if (this.stageConfig.targetGems || this.stageConfig.specialGems) {
                if (!this.requirementsCompleted) {
                    return 'Collect All Required Gems';
                }
            }
            
            // Default score-based defeat message
            return 'Score Target Not Reached';
        },
        hasRequirements() {
            return !!(this.stageConfig.targetGems || this.stageConfig.specialGems);
        },
        hasLargeRequirements() {
            const targetGemsCount = Object.keys(this.stageConfig.targetGems || {}).length;
            const specialGemsCount = Object.keys(this.stageConfig.specialGems || {}).length;
            return (targetGemsCount + specialGemsCount) > 6;
        }
    },
    methods: {
        async applyVariables(web3Vars) {
            await this.$store.dispatch("appUser/fetchMember");
            await this.$store.dispatch("appUser/fetchWalletAddressGames");
            await this.$store.dispatch("inventory/fetchUserInventory");
            await this.$store.dispatch('inventory/fetchSystemInventory');
            EventBus.emit('addressLoaded');
        },
        testTreasureChest() {
        TreasureEventBus.$emit('dropTreasureChest');
        },
        handleTimeUp() {
            var self = this;
            EventBus.on('finalMatchingDone', () => {
                self.$nextTick(async()=>{
                    // Check requirements before submitting
                    self.checkRequirements();
                    await self.submitGame();
                    if (self.countdownStarted) {
                        this.$refs.gameTimerRef.pause();
                    }
                    self.gameEndModalOpen = true;
                })
            });
            EventBus.emit('timerEnd');
        },
    
       
        resetGame(next = false) {
            var self = this;
            self.gameEndModalOpen = false;
            self.pauseModalOpen = false;
            self.scoreText = 0;
            self.gamePaused = false;
            self.requirementsCompleted = false; // Reset requirements flag
            
            // Reset stage requirements counters
            if (self.$refs.gameTargetsRef) {
                self.$refs.gameTargetsRef.initializeTargets();
            }
            
            self.$nextTick(async () => {
                if (next) {
                    await this.initializeGame();
                    EventBus.emit('resetGame', self.stage);
                } else {
                    EventBus.emit('resetGame');
                }
            });
        },
        pauseGame(){
            if (this.stageNo>20)return;
            this.gamePaused = true;
            EventBus.emit('pauseGame');
            if (this.countdownStarted) {
                this.$refs.gameTimerRef.pause();
            }
        },
        resumeGame(){
            this.gamePaused = false;
            EventBus.emit('resumeGame');
            if (this.countdownStarted) {
                this.$refs.gameTimerRef.resume();
            }
        },
        openModal(modalType) {
            if (modalType === 'setting') {
                this.settingModalOpen = true;
            } else if (modalType === 'pause') {
                this.pauseModalOpen = true;
            }
            EventBus.emit('pauseGame');
            EventBus.emit('requestSoundVolume'); // requests sound volume
            if (this.countdownStarted) {
                this.$refs.gameTimerRef.pause();
            }
        },
        closeModal(modalType) {
            if (modalType === 'setting') {
                this.settingModalOpen = false;
            } else if (modalType === 'pause') {
                this.pauseModalOpen = false;
            }
            EventBus.emit('resumeGame');
            if (this.countdownStarted && !this.gamePaused) {
                this.$refs.gameTimerRef.resume();
            }
        },
        async initStage(to) {
            await this.$store.dispatch('game/fetchStages');
            
            // TODO: Add check here if user has unlocked the stage
            const query = (to || {}).query || this.$router.currentRoute.query

            if(this.stageCheck(query.stage).unlocked){ // if stage has been unlocked
                if (query.stage) this.currentStage = query.stage;
                this.stageConfig = stages[query.stage - 1];
                this.movesText = +(this.stageConfig.moves||0);
            }else{ // if locked redirect to stage list
                this.$prompt.toast(this.getLabel('lbl_stageNotUnlockedYet'), 'error');
                this.$router.replace({name:'game-title'});
            }

        },
        async initializeGame(to) {
            var self = this;
            this.cleanupListeners();

            await self.initStage(to);

            this.playId = this.appUser.member.memberId + new Date().getTime().toString() + this.stageConfig.stage;
            this.$set(this.playIdUsedMap, this.playId, false);

            await this.$store.dispatch("game/newGamePlayRequest", {gameLevel: this.stageConfig.stage});

            this.countdownStarted = false;
            this.scoreText = 0;
            if (this.$refs.gameTimerRef) {
                this.$refs.gameTimerRef.stopCountdown();
            }
            // start game on specific stage 
            if (this.game) {
                this.game.destroy(true);
                this.game = null;
            }

            // Make stage config available globally for the game scene
            window.gameStageConfig = this.stageConfig;

            this.game = StartGame('game-container', this.stageConfig.stage);

            // Group all event listeners
            const eventHandlers = {
                'gameReady': () => {
                    self.initVolume();
                },
                'gameStart': () => {
                    if (this.showTimer && this.$refs.gameTimerRef.startCountdown) {
                        this.countdownStarted = true;
                        this.$refs.gameTimerRef.startCountdown(this.stageConfig.duration);
                    }
                    if(this.showTargets) {
                        this.$nextTick(() => {
                            this.$refs.gameTargetsRef.initializeTargets(this.stageConfig.targetGems);
                        });
                    }
                },
                'updateScore': (newScore) => {
                    if(this.$refs.scoreDisplay) {
                        this.$refs.scoreDisplay.updateScore(newScore);
                    }
                },
                'validUserSwapAction': () => {
                    self.movesText -= 1;
                    if(+self.movesText <= 0 && 
                    (self.stageConfig.type === CONSTANTS.stageTypes.TIME_MOVE_BASED || 
                     self.stageConfig.type === CONSTANTS.stageTypes.SCORE_MOVE_BASED)) {
                        self.handleTimeUp();
                        if (this.countdownStarted) {
                            this.$refs.gameTimerRef.pause();
                        }
                    }
                },
                'tileDestroyed': (tileData) => {
                    if(this.$refs.gameTargetsRef) {
                        this.$refs.gameTargetsRef.handleTileDestroyed(tileData);
                        this.checkRequirements(); // Add check after tile destruction
                    }
                },
                'specialGemCreated': (data) => {
                    if(this.$refs.gameTargetsRef) {
                        this.$refs.gameTargetsRef.handleSpecialGemCreated(data);
                        this.checkRequirements(); // Add check after special gem creation
                    }
                }
            };

            // Register all event handlers
            Object.entries(eventHandlers).forEach(([event, handler]) => {
                EventBus.off(event); // Remove any existing listeners
                EventBus.on(event, handler); // Add new listener
            });

            EventBus.on('responseSoundVolume', (vol) => {
                if (this.$refs.pauseModalRef.initVolume) {
                    this.$refs.pauseModalRef.initVolume(vol);
                }
            });
            EventBus.on('switchedAccount', ()=>{
                this.cleanupListeners();
                this.game.destroy(true);
                this.game = null;
                this.$router.replace({name:'tokens'});
            })
            
        },
        initVolume() {
            var me = this;
            me.$store.dispatch('game/initSettings');
            EventBus.emit("changeSFX", (String(me.gameSettings.sfx).toLowerCase() === 'true'));
            EventBus.emit("changeBGM", (String(me.gameSettings.bgm).toLowerCase() === 'true'));
        },
        computeGameHash(key) {   
                     
            const timestamp = Date.now();
            const walletAddress = this.$store.state.appUser.walletAddress;
            const gameId = this.$store.state.appUser.games.items.find(game => game.gameCode === this.$store.state.game.gameCode).gameId;
            const score = +this.scoreText;
            const level = +this.stageConfig.stage;
            const grade = +this.stars;
            const duration = +(this.stageConfig.duration || 0) * 60 * 1000;
            const playId = this.playId;
            const dataToEncrypt = JSON.stringify({ 
                walletAddress, 
                gameId, 
                score, 
                level, 
                grade, 
                duration, 
                timestamp,
                playId
            });
            
            // Compute SHA-256 hash of the key
            let hashedKey = CryptoJS.SHA256(key).toString();

            hashedKey = CryptoJS.SHA256(hashedKey).toString();
            
            // Use the hashed key for encryption
            return CryptoJS.AES.encrypt(dataToEncrypt, hashedKey).toString();            
        },
        async submitGame() {
            if(this.playIdUsedMap[this.playId]) return;
            this.playIdUsedMap[this.playId] = true;

            // Compute the hash
            const hash = this.computeGameHash(this.getKey);            
            
            // await this.$store.dispatch('game/submitGame', {
            //     level: +this.stageConfig.stage,
            //     score: +this.scoreText, // TODO: encrypt score
            //     duration: +(this.stageConfig.duration||0) * 60 * 1000,
            //     playedOn: new Date().toISOString(),
            //     silent: true,
            //     grade: +this.stars,
            //     refId:hash,
            //     playId: this.playId
            // });

            await this.$store.dispatch("game/endGame", {
                level: +this.stageConfig.stage,
                score: +this.scoreText, 
                grade: +this.stars,
                gameData: {"currentStage": {"index": 0, "currentLevelIndex": +this.stageConfig.stage}}
            });
            console.log("dispatched endgame");

            await this.$store.dispatch("appUser/fetchWalletAddressGames");
            await this.$store.dispatch('game/fetchStages');
        },
        cleanupListeners() {
            const eventListeners = [
                'finalMatchingDone',
                'resetGame',
                'pauseGame',
                'resumeGame',
                'timerEnd',
                'updateScore',
                'gameStart',
                'changeVolume',
                'responseSoundVolume',
                'requestSoundVolume',
                'changeBGM',
                'changeSFX',
                'gameReady',
                'validUserSwapAction',
                'tileDestroyed',
                'addressLoaded',
                'switchedAccount'
            ];

            eventListeners.forEach(event => {
                EventBus.off(event);
            });
        },
        convertSpecialGems(specialGems) {
            if (!specialGems) return {};
            
            const converted = {};
            Object.entries(specialGems).forEach(([type, value]) => {
                if (typeof value === 'number') {
                    converted[type] = { count: value };
                } else if (typeof value === 'object') {
                    converted[type] = {
                        count: value.count,
                        color: value.color
                    };
                }
            });
            return converted;
        },
        checkRequirements() {
            if (!this.stageConfig.targetGems && !this.stageConfig.specialGems) {
                this.requirementsCompleted = true;
                return;
            }

            if (this.$refs.gameTargetsRef) {
                const isCompleted = this.$refs.gameTargetsRef.validateCompletion();
                this.requirementsCompleted = isCompleted;
            }
        }
    },

    mounted() {
        this.$nextTick(async () => {
            console.log('MOUNTED TILEMATCH.VUE');
            EventBus.on('addressLoaded', async ()=>{
                await this.initializeGame();
            });
            
            // Add listeners for requirement updates
            EventBus.on('tileDestroyed', this.checkRequirements);
            EventBus.on('specialGemCreated', this.checkRequirements);
        });
    },

    beforeDestroy() {
        if (this.game) {
            this.cleanupListeners();
            EventBus.off('tileDestroyed', this.checkRequirements);
            EventBus.off('specialGemCreated', this.checkRequirements);
            this.game.destroy(true);
            this.game = null;
            window.gameStageConfig = null;
        }
    },
    watch: {
        // Add this watcher to handle route changes
        '$route'(to, from) {
            if (to.query.stage !== from.query.stage) {
                this.resetGame(true);
            }
        }
    }
};
</script>


<style lang="scss">
.game-border {
    background: url('/assets/robot-dog/game-border.png');
    background-repeat: no-repeat;
    background-size: 100%;
    background-position: center;
    margin-bottom: 2px;
}

.score-container {
    width: 180px;
    height: 50px;
    background: url('/assets/robot-dog/game-ui/ui-score-container.png');
    background-repeat: no-repeat;
    background-size: 100% 100%;
    background-position: center;
}

.stage-container {
    height: 100px;
    width: 80px;
    background: url('/assets/robot-dog/game-ui/ui-stage-container.png');
    background-repeat: no-repeat;
    background-size: 100% 100%;
    background-position: center;
    z-index: 2;
    position: relative;
}

.timer-left-container {
    padding: 5px;
    border-radius: 20px 0 0 20px;
    background: #261a58;
    box-sizing: border-box;
    border: 2px solid #415275;
    margin-bottom: 60px;
    z-index: 2;
}

.timer-right-container {
    padding: 5px;
    border-radius: 0 20px 20px 0;
    background: #261a58;
    box-sizing: border-box;
    border: 2px solid #415275;
    margin-bottom: 60px;
}

.custom-cursor {
    cursor: url('/assets/robot-dog/skull-cursor.png'), auto;
}


.score-pulse {
    animation: pulse 0.3s ease-in-out;
}

@keyframes pulse {
    0% {
        transform: scale(1);
    }

    50% {
        transform: scale(1.2);
    }

    100% {
        transform: scale(1);
    }
}

.score-pop {
    position: absolute;
    animation: slide-in 0.5s ease-in-out;
    font-size: 1.2em;
    color: green;
}

@keyframes slide-in {
    0% {
        opacity: 0;
        transform: translateX(100%);
    }


    100% {
        opacity: 1;
        transform: translateX(0);
    }
}

.requirements-panel {
    position: absolute;
    top: 90px;
    left: 15px;
    width: fit-content;
    max-width: 195px;
    background: rgba(38, 26, 88, 0.6);
    border: 2px solid #415275;
    border-radius: 8px;
    padding: 4px;
    z-index: 1;
    display: flex;
    justify-content: flex-start;
}

.game-label {
    z-index: 2;
    transition: all 0.3s ease;
    position: relative;
    
    &.timer-adjusted {
        &.large-requirements {
            margin-top: 45px;
            position: absolute;
            right: 0px;
            width: auto !important;
            transform: none;
            top: 90px;
        }
    }
}

.timer-container {
    width: 100%;
    display: flex;
    justify-content: flex-end;
    align-items: center;
    transition: all 0.3s ease;
}

.powerups-container {
    position: absolute !important;
    top: 105px;
    right: 15px;
    width: auto !important;
    z-index: 2;
}
</style>

